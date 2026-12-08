function smallestStringWithSwaps(s, pairs) {
  const n = s.length;
  const parent = Array.from({ length: n }, (_, i) => i);
  const findRoot = (x) => {
    while (parent[x] !== x) {
      parent[x] = parent[parent[x]];
      x = parent[x];
    }
    return x;
  };

  for (const [a, b] of pairs) {
    const ra = findRoot(a), rb = findRoot(b);
    if (ra !== rb) parent[ra] = rb;
  }

  const groups = new Map();
  for (let i = 0; i < n; i++) {
    const root = findRoot(i);
    if (!groups.has(root)) groups.set(root, []);
    groups.get(root).push(i);
  }

  const out = s.split("");
  for (const positions of groups.values()) {
    const letters = positions.map((i) => s[i]).sort();
    positions.forEach((pos, k) => {
      out[pos] = letters[k];
    });
  }
  return out.join("");
}
