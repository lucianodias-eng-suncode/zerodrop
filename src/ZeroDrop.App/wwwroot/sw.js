// Network first, cache as fallback: updates arrive when online, the app still opens offline.
const CACHE = 'zerodrop-v1';
const SHELL = ['./', 'index.html', 'app.css', 'interop.js', 'register-sw.js', 'manifest.webmanifest', 'icon.svg',
  '_framework/blazor.webassembly.js', '_framework/blazor.boot.json', '_framework/dotnet.js'];

self.addEventListener('install', (event) => {
  event.waitUntil((async () => {
    const cache = await caches.open(CACHE);
    await cache.addAll(SHELL);
    const boot = await (await cache.match('_framework/blazor.boot.json')).json();
    const files = Object.values(boot.resources)
      .filter((group) => group && typeof group === 'object')
      .flatMap((group) => Object.keys(group))
      .filter((file) => /\.(wasm|js|dat)$/.test(file));
    // Some names listed in the boot file are optional; a missing one must not block the install.
    await Promise.allSettled(files.map((file) => cache.add('_framework/' + file)));
    await self.skipWaiting();
  })());
});

self.addEventListener('activate', (event) => {
  event.waitUntil(caches.keys()
    .then((keys) => Promise.all(keys.filter((key) => key !== CACHE).map((key) => caches.delete(key))))
    .then(() => self.clients.claim()));
});

self.addEventListener('fetch', (event) => {
  const { request } = event;
  if (request.method !== 'GET' || new URL(request.url).origin !== location.origin) return;
  event.respondWith((async () => {
    const cache = await caches.open(CACHE);
    try {
      const fresh = await fetch(request);
      if (fresh.ok) await cache.put(request, fresh.clone());
      return fresh;
    } catch {
      return (await cache.match(request, { ignoreSearch: true }))
        || (request.mode === 'navigate' ? cache.match('index.html') : Response.error());
    }
  })());
});
