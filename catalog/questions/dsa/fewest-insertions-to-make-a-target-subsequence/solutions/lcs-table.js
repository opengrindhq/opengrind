function fewestInsertions(target, arr) {
  const m = target.length;
  // kept[j]: longest common subsequence of the values read so far and the first j of target
  let kept = new Array(m + 1).fill(0);
  for (const value of arr) {
    const row = new Array(m + 1).fill(0);
    for (let j = 1; j <= m; j++) {
      if (target[j - 1] === value) row[j] = kept[j - 1] + 1;
      else row[j] = Math.max(kept[j], row[j - 1]);
    }
    kept = row;
  }
  return m - kept[m];
}
