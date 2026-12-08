function findTheString(lcp) {
  const n = lcp.length;
  const group = new Array(n).fill(-1);
  let groups = 0;
  for (let i = 0; i < n; i++) {
    if (group[i] >= 0) continue;
    if (groups === 26) return "";
    group[i] = groups;
    for (let j = i + 1; j < n; j++) {
      if (group[j] < 0 && lcp[i][j] > 0) group[j] = groups;
    }
    groups++;
  }
  let below = new Array(n + 1).fill(0);
  for (let i = n - 1; i >= 0; i--) {
    const row = new Array(n + 1).fill(0);
    for (let j = n - 1; j >= 0; j--) {
      if (group[i] === group[j]) row[j] = below[j + 1] + 1;
    }
    for (let j = 0; j < n; j++) {
      if (row[j] !== lcp[i][j]) return "";
    }
    below = row;
  }
  let word = "";
  for (let i = 0; i < n; i++) word += String.fromCharCode(97 + group[i]);
  return word;
}
