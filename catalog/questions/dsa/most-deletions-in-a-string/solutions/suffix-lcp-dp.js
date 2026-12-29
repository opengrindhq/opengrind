function maxDeleteOperations(s) {
  const n = s.length;
  const best = new Array(n).fill(0); // best[i]: the most operations for the letters from place i on
  let below = new Array(n + 1).fill(0); // the row of match for place i + 1
  for (let i = n - 1; i >= 0; i--) {
    const match = new Array(n + 1).fill(0); // match[j]: how many letters in a row are the same from i and from j
    for (let j = i + 1; j < n; j++) {
      if (s[i] === s[j]) {
        const after = below[j + 1];
        const same = 1 + after;
        match[j] = same;
      }
    }
    best[i] = 1; // delete everything from place i on
    for (let size = 1; size <= Math.floor((n - i) / 2); size++) {
      const rest = i + size;
      if (match[rest] >= size) {
        const total = 1 + best[rest];
        best[i] = Math.max(best[i], total);
      }
    }
    below = match;
  }
  return best[0];
}
