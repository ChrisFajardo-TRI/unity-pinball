const CACHE = 'pinball-v1';
const ASSETS = [
  '.', 'index.html', 'manifest.webmanifest', 'icon-192.png', 'icon-512.png',
  'Build/docs.loader.js', 'Build/docs.framework.js.unityweb',
  'Build/docs.data.unityweb', 'Build/docs.wasm.unityweb',
  'TemplateData/style.css',
];
self.addEventListener('install', e => {
  e.waitUntil(caches.open(CACHE).then(c => c.addAll(ASSETS)).then(() => self.skipWaiting()));
});
self.addEventListener('activate', e => {
  e.waitUntil(caches.keys().then(keys =>
    Promise.all(keys.filter(k => k !== CACHE).map(k => caches.delete(k)))).then(() => self.clients.claim()));
});
self.addEventListener('fetch', e => {
  e.respondWith(caches.match(e.request).then(r => r || fetch(e.request)));
});
