window.zerodrop = {
  load(key) { try { return localStorage.getItem(key); } catch { return null; } },
  save(key, value) { try { localStorage.setItem(key, value); return true; } catch { return false; } },
  browserLanguage() { return navigator.language || 'en'; },
  setLanguage(code) { document.documentElement.lang = code; },
  download(name, type, text) {
    const link = document.createElement('a');
    link.href = URL.createObjectURL(new Blob([text], { type: type + ';charset=utf-8' }));
    link.download = name;
    link.click();
    setTimeout(() => URL.revokeObjectURL(link.href), 1000);
  },
};
