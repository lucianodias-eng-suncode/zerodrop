"""Real browser check of the published app: Android (Chromium) and iPhone (WebKit), portrait and landscape.

Expects the site to be served on 127.0.0.1:8080.
"""
import subprocess
import sys
import time

from playwright.sync_api import expect, sync_playwright

BASE = "http://127.0.0.1:8080/"
TARGETS = (("chromium", "Pixel 7"), ("chromium", "Galaxy S9+"), ("webkit", "iPhone 13"), ("webkit", "iPhone SE"))
EXPECTED = {"en-US": ("en", "$13.50"), "pt-BR": ("pt", "R$ 13,50"), "fr-FR": ("fr", "13,50\u00a0€")}


def check(page, total, offline_capable):
    page.fill("#name", "<b>Demo</b> Music")
    page.fill("#price", "13,50")
    page.locator("#inuse").uncheck()
    page.locator("#add").tap()
    expect(page.locator("#list li")).to_have_count(1)
    expect(page.locator("#list li b")).to_have_text("<b>Demo</b> Music")
    expect(page.locator("#monthly")).to_have_text(total)
    page.fill("#price", "abc")
    page.locator("#add").tap()
    expect(page.locator("form [role=alert]")).to_be_visible()
    for box in [b.bounding_box() for b in page.locator("button, select, input:not([type=checkbox])").all()]:
        assert box["height"] >= 43.5, f"tap target of {box['height']}px"
    wide = page.evaluate("document.documentElement.scrollWidth - document.documentElement.clientWidth")
    assert wide <= 0, f"horizontal scroll of {wide}px"
    page.reload()
    expect(page.locator("#list li")).to_have_count(1, timeout=30000)
    if offline_capable:
        page.evaluate("navigator.serviceWorker.ready.then(() => true)")
        page.reload()
        expect(page.locator("#list li")).to_have_count(1, timeout=30000)
        page.context.set_offline(True)
        page.reload()
        expect(page.locator("#list li")).to_have_count(1, timeout=30000)
        page.context.set_offline(False)
    with page.expect_download() as download:
        page.locator("#csv").tap()
    assert download.value.suggested_filename == "zerodrop.csv"
    page.locator("#list button").tap()
    expect(page.locator("#list li")).to_have_count(0)


def main(engines):
    server = subprocess.Popen([sys.executable, "scripts/serve.py"])
    failures = []
    try:
        time.sleep(1.5)
        with sync_playwright() as pw:
            for engine, device in TARGETS:
                if engine not in engines:
                    continue
                browser = getattr(pw, engine).launch()
                for suffix in ("", " landscape"):
                    for locale, (language, total) in EXPECTED.items():
                        name = f"{engine} {device}{suffix} {locale}"
                        context = browser.new_context(**pw.devices[device + suffix], locale=locale, accept_downloads=True)
                        page = context.new_page()
                        errors = []
                        page.on("pageerror", lambda e, errors=errors: errors.append(str(e)))
                        page.on("console", lambda m, errors=errors: m.type == "error" and errors.append(m.text))
                        try:
                            page.goto(BASE)
                            expect(page.locator("#add")).to_be_visible(timeout=60000)
                            assert page.evaluate("document.documentElement.lang") == language, "wrong language"
                            check(page, total, engine == "chromium")
                            assert not errors, f"page errors: {errors}"
                            print("ok  ", name)
                        except Exception as error:  # report every device, then fail
                            failures.append(name)
                            print("FAIL", name, error, errors)
                        context.close()
                browser.close()
    finally:
        server.terminate()
    print(f"failures: {len(failures)}")
    return 1 if failures else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:] or ["chromium", "webkit"]))
