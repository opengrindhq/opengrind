function palindromePairs(words) {
  const index = new Map();
  words.forEach((w, i) => index.set(w, i));
  const reverse = (t) => [...t].reverse().join('');
  const found = new Set();
  words.forEach((w, i) => {
    for (let p = 0; p <= w.length; p++) {
      const left = w.slice(0, p), right = w.slice(p);
      const leftBack = reverse(left), rightBack = reverse(right);
      const after = right === rightBack ? index.get(leftBack) : undefined;
      if (after !== undefined && after !== i) found.add(i * 100000 + after);
      const before = left === leftBack ? index.get(rightBack) : undefined;
      if (before !== undefined && before !== i) found.add(before * 100000 + i);
    }
  });
  return Array.from(found, (code) => [Math.floor(code / 100000), code % 100000]);
}
