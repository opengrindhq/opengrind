function canReachCorner(xCorner, yCorner, circles) {
  const X = BigInt(xCorner);
  const Y = BigInt(yCorner);
  const m = circles.length;
  const topLeft = m;
  const bottomRight = m + 1;
  const parent = Array.from({ length: m + 2 }, (_, i) => i);
  const root = (v) => {
    while (parent[v] !== v) {
      parent[v] = parent[parent[v]];
      v = parent[v];
    }
    return v;
  };
  const join = (a, b) => {
    parent[root(a)] = root(b);
  };
  const smaller = (a, b) => (a < b ? a : b);
  const sq = (v) => v * v;
  const xs = circles.map((c) => BigInt(c[0]));
  const ys = circles.map((c) => BigInt(c[1]));
  const rs = circles.map((c) => BigInt(c[2]));
  for (let i = 0; i < m; i++) {
    const x = xs[i];
    const y = ys[i];
    const r2 = sq(rs[i]);
    const cx = smaller(x, X);
    const cy = smaller(y, Y);
    if (smaller(sq(x) + sq(y - cy), sq(y - Y) + sq(x - cx)) <= r2) join(i, topLeft);
    if (smaller(sq(y) + sq(x - cx), sq(x - X) + sq(y - cy)) <= r2) join(i, bottomRight);
  }
  for (let i = 0; i < m; i++) {
    for (let j = i + 1; j < m; j++) {
      const dx = xs[i] - xs[j];
      const dy = ys[i] - ys[j];
      const sr = rs[i] + rs[j];
      if (sq(dx) + sq(dy) <= sq(sr)) join(i, j);
    }
  }
  return root(topLeft) !== root(bottomRight);
}
