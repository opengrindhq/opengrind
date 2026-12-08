function cycleLengthQueries(n, queries) {
  return queries.map(([x, y]) => {
    let a = x;
    let b = y;
    const da = 32 - Math.clz32(a);
    const db = 32 - Math.clz32(b);
    if (da > db) a >>= da - db;
    else if (db > da) b >>= db - da;
    const top = a === b ? a : a >> (32 - Math.clz32(a ^ b));
    const dt = 32 - Math.clz32(top);
    return da + db - 2 * dt + 1;
  });
}
