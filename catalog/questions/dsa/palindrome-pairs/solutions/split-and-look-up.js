function palindromePairs(words) {
  const index = new Map();
  words.forEach((w, i) => index.set(w, i));
  const reverse = (t) => [...t].reverse().join('');
  const isPalin = (t) => t === reverse(t);
  const found = new Set();
  words.forEach((w, i) => {
    for (let p = 0; p <= w.length; p++) {
      const left = w.slice(0, p);
      const right = w.slice(p);
      if (isPalin(right) && index.has(reverse(left))) {
        const j = index.get(reverse(left));
        if (j !== i) found.add(i * 100000 + j);
      }
      if (isPalin(left) && index.has(reverse(right))) {
        const j = index.get(reverse(right));
        if (j !== i) found.add(j * 100000 + i);
      }
    }
  });
  return Array.from(found, (code) => [Math.floor(code / 100000), code % 100000]);
}
