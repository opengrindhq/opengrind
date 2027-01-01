function cycleLengthQueries(n, queries) {
  const out = [];
  for (const [x, y] of queries) {
    let a = x;
    let b = y;
    // A label's row in the tree, counted from 1, is its number of bits.
    const da = 32 - Math.clz32(a);
    const db = 32 - Math.clz32(b);
    if (da > db) a >>= da - db;
    else if (db > da) b >>= db - da;
    // How many digits at the end, counting from the first one that differs.
    const differ = a ^ b;
    const split = 32 - Math.clz32(differ);
    const top = a >> split;
    const dt = 32 - Math.clz32(top);
    const length = da + db - 2 * dt + 1;
    out.push(length);
  }
  return out;
}
