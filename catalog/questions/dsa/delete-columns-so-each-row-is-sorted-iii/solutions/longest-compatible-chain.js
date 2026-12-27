function minDeletionSize(strs) {
  const m = strs[0].length;
  const longest = new Array(m).fill(1);
  for (let j = 0; j < m; j++) {
    for (let i = 0; i < j; i++) {
      let fits = true;
      for (const row of strs) {
        if (row[i] > row[j]) {
          fits = false;
          break;
        }
      }
      if (fits) longest[j] = Math.max(longest[j], longest[i] + 1);
    }
  }
  const most = Math.max(...longest);
  return m - most;
}
