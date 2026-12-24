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

  // A shared edge that is kept serves both travellers, so shared edges go first.
  for (const [kind, u, v] of edges) {
    if (kind === 3) {
      const joinsAlice = join(alice, u, v);
      const joinsBob = join(bob, u, v);
      if (joinsAlice) aliceGroups--;
      if (joinsBob) bobGroups--;
      if (joinsAlice || joinsBob) kept++;
    }
  }
  for (const [kind, u, v] of edges) {
    if (kind === 1) {
      const joinsAlice = join(alice, u, v);
      if (joinsAlice) {
        aliceGroups--;
        kept++;
      }
    } else if (kind === 2) {
      const joinsBob = join(bob, u, v);
      if (joinsBob) {
        bobGroups--;
        kept++;
      }
    }
  }

  if (aliceGroups !== 1 || bobGroups !== 1) return -1;
  return edges.length - kept;
}
