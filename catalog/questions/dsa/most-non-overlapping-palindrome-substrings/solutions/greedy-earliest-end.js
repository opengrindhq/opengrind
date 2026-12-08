function maxPalindromes(s, k) {
  const n = s.length;
  // pal[a][b] is true when s[a..b] reads the same forwards and backwards.
  const pal = [];
  for (let a = 0; a < n; a++) pal.push(new Array(n).fill(false));
  for (let a = n - 1; a >= 0; a--)
    for (let b = a; b < n; b++)
      if (s[a] === s[b] && (b - a < 2 || pal[a + 1][b - 1]))
        pal[a][b] = true;

  let count = 0, last = -1;
  for (let end = 0; end < n; end++)
    for (let start = last + 1; start <= end - k + 1; start++)
      if (pal[start][end]) {
        count++;
        last = end;
        break;
      }
  return count;
}
