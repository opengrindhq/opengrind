function minDeletionSize(strs) {
  const m = strs[0].length;
  const longest = new Array(m).fill(1);
  for (let j = 0; j < m; j++) {
    for (let i = 0; i < j; i++) {
      let ok = true;
      for (const row of strs) {
        if (row[i] > row[j]) {
          ok = false;
          break;
        }
      }
      if (ok) longest[j] = Math.max(longest[j], longest[i] + 1);
    }
  }
  return m - Math.max(...longest);
}
