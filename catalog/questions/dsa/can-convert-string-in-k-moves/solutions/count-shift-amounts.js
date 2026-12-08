function canConvertString(s, t, k) {
  if (s.length !== t.length) return false;
  const needed = new Array(26).fill(0);
  for (let i = 0; i < s.length; i++) {
    const d = ((t.charCodeAt(i) - s.charCodeAt(i)) % 26 + 26) % 26;
    if (d !== 0) needed[d]++;
  }
  for (let d = 1; d < 26; d++) {
    const usable = k >= d ? Math.floor((k - d) / 26) + 1 : 0;
    if (needed[d] > usable) return false;
  }
  return true;
}
