function findValidPair(s) {
  for (let i = 0; i + 1 < s.length; i++) {
    const pair = s.substring(i, i + 2);
    const a = Number(pair[0]), b = Number(pair[1]);
    let countA = 0, countB = 0;
    for (const c of s) {  // read the whole string again for this pair
      const digit = Number(c);
      if (digit === a) countA++;
      if (digit === b) countB++;
    }
    if (a !== b && countA === a && countB === b) return pair;
  }
  return "";
}
