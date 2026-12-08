function maxNumEdgesToRemove(n, edges) {
  const find = (parent, x) => {
    while (parent[x] !== x) {
      parent[x] = parent[parent[x]];
      x = parent[x];
    }
    return x;
  };
  const join = (parent, a, b) => {
    const ra = find(parent, a), rb = find(parent, b);
    if (ra === rb) return false;
    parent[ra] = rb;
    return true;
  };

  const alice = Array.from({ length: n + 1 }, (_, i) => i);
  const bob = Array.from({ length: n + 1 }, (_, i) => i);
  let aliceGroups = n, bobGroups = n, kept = 0;

  for (const [kind, u, v] of edges) {
    if (kind === 3) {
      const a = join(alice, u, v);
      const b = join(bob, u, v);
      if (a) aliceGroups--;
      if (b) bobGroups--;
      if (a || b) kept++;
    }
  }
  for (const [kind, u, v] of edges) {
    if (kind === 1 && join(alice, u, v)) {
      aliceGroups--;
      kept++;
    } else if (kind === 2 && join(bob, u, v)) {
      bobGroups--;
      kept++;
    }
  }

  if (aliceGroups !== 1 || bobGroups !== 1) return -1;
  return edges.length - kept;
}
