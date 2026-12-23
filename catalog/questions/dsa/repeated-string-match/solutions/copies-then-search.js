function repeatedStringMatch(a, b) {
  const copies = Math.ceil(b.length / a.length);
  for (let k = copies; k <= copies + 1; k++) {
    const joined = a.repeat(k);
    const start = joined.indexOf(b);
    if (start >= 0) return k;
  }
  return -1;
}
