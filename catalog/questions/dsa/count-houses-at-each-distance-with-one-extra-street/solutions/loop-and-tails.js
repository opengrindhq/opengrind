function countPairsByDistance(n, x, y) {
  const a = Math.min(x, y), b = Math.max(x, y);
  if (a === b) {
    const same = [];
    for (let k = 1; k <= n; k++) same.push(2 * (n - k));
    return same;
  }
  const loop = b - a + 1, half = Math.floor(loop / 2);
  const around = new Array(half + 1).fill(0);
  for (let t = 1; t <= half; t++) around[t] = 2 * t < loop ? 2 : 1;
  const count = new Array(n + 4).fill(0);
  for (let t = 1; t <= half; t++) count[t] += (2 * t < loop) ? loop : Math.floor(loop / 2);
  for (const size of [a - 1, n - b]) {
    for (let d = 1; d <= size; d++) count[d] += 1;
    const diff = new Array(n + 4).fill(0);
    for (let t = 1; t <= half; t++) {
      diff[t + 1] += around[t];
      diff[t + size + 1] -= around[t];
    }
    let run = 0;
    for (let k = 0; k < n + 4; k++) {
      run += diff[k];
      count[k] += run;
    }
    for (let t = 1; t < size; t++) count[t] += size - t;
  }
  const aHang = a - 1, bHang = n - b;
  const diff = new Array(n + 4).fill(0);
  for (let d1 = 1; d1 <= aHang; d1++) {
    diff[d1 + 2] += 1;
    diff[d1 + 2 + bHang] -= 1;
  }
  let run = 0;
  for (let k = 0; k < n + 4; k++) {
    run += diff[k];
    count[k] += run;
  }
  const result = [];
  for (let k = 1; k <= n; k++) result.push(2 * count[k]);
  return result;
}
