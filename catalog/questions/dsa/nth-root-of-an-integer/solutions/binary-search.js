function nthRoot(n, m) {
  let low = 1, high = m;
  while (low <= high) {
    const mid = Math.floor((low + high) / 2);
    let power = 1;
    for (let i = 0; i < n && power <= m; i++) power *= mid;
    if (power === m) return mid;
    if (power < m) low = mid + 1;
    else high = mid - 1;
  }
  return -1;
}
