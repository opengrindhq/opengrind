function findValidPair(s) {
  const counts = new Array(10).fill(0);  // counts[d] is how many times the digit d is in s
  for (const c of s) {
    const digit = Number(c);
    counts[digit]++;
  }
  for (let i = 0; i + 1 < s.length; i++) {
    const pair = s.substring(i, i + 2);
    const a = Number(pair[0]), b = Number(pair[1]);
    if (a !== b && counts[a] === a && counts[b] === b) return pair;
  }
  return "";
}
