function repeatedStringMatch(a, b) {
  const copies = Math.ceil(b.length / a.length);
  for (let k = copies; k <= copies + 1; k++) {
    if (a.repeat(k).includes(b)) return k;
  }
  return -1;
}
