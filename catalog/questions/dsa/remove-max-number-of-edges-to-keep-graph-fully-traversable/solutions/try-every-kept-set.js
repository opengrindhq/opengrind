function maxNumEdgesToRemove(n, edges) {
  const reachesAll = (chosen, own) => {
    const parent = Array.from({ length: n + 1 }, (_, i) => i);
    const find = (x) => {
      while (parent[x] !== x) {
        parent[x] = parent[parent[x]];
        x = parent[x];
      }
      return x;
    };
    let groups = n;
    for (const [kind, u, v] of chosen) {
      if (kind === own || kind === 3) {
        const ru = find(u), rv = find(v);
        if (ru !== rv) {
          parent[ru] = rv;
          groups--;
        }
      }
    }
    return groups === 1;
  };

  const m = edges.length;
  let fewest = null;
  for (let mask = 0; mask < 2 ** m; mask++) {
    const chosen = edges.filter((_, i) => Math.floor(mask / 2 ** i) % 2 === 1);
    const size = chosen.length;
    if (fewest !== null && size >= fewest) continue;
    const aliceOk = reachesAll(chosen, 1);
    const bobOk = reachesAll(chosen, 2);
    if (aliceOk && bobOk) fewest = size;
  }
  if (fewest === null) return -1;
  return m - fewest;
}
