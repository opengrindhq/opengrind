function findValidPair(s) {
  const counts = new Array(10).fill(0);
  for (const c of s) counts[Number(c)]++;
  for (let i = 0; i + 1 < s.length; i++) {
    const a = Number(s[i]), b = Number(s[i + 1]);
    if (a !== b && counts[a] === a && counts[b] === b) return s.substring(i, i + 2);
  }
  return "";
}
