"""Static server for local checks. Applies the headers of wwwroot/_headers, like Cloudflare Pages does."""
import functools
import http.server
import pathlib
import sys


def headers_of(root):
    lines = (root / "_headers").read_text(encoding="utf-8").splitlines()
    return [tuple(part.strip() for part in line.split(":", 1)) for line in lines if line.startswith("  ")]


class Handler(http.server.SimpleHTTPRequestHandler):
    extensions_map = {**http.server.SimpleHTTPRequestHandler.extensions_map,
                      ".wasm": "application/wasm", ".js": "text/javascript", ".webmanifest": "application/manifest+json"}
    extra = []

    def end_headers(self):
        for name, value in self.extra:
            self.send_header(name, value)
        super().end_headers()

    def log_message(self, *args):
        pass


def main():
    root = pathlib.Path(sys.argv[1] if len(sys.argv) > 1 else "output/wwwroot").resolve()
    Handler.extra = headers_of(root)
    address = ("127.0.0.1", int(sys.argv[2]) if len(sys.argv) > 2 else 8080)
    print(f"http://{address[0]}:{address[1]}/")
    http.server.ThreadingHTTPServer(address, functools.partial(Handler, directory=str(root))).serve_forever()


if __name__ == "__main__":
    main()
