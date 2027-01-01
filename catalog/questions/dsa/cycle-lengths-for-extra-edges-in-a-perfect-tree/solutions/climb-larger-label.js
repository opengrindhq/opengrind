function cycleLengthQueries(n, queries) {
  const out = [];
  for (const [x, y] of queries) {
    let a = x;
    let b = y;
    let edges = 0;
    while (a !== b) {
      const larger = a > b ? a : b;
      const parent = larger >> 1;
      if (a > b) a = parent;
      else b = parent;
      edges++;
    }
    const length = edges + 1;
    out.push(length);
  }
  return out;
}
