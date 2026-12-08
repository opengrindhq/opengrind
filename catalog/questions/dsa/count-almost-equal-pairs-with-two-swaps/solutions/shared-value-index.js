function countAlmostEqualPairs(nums) {
  const reach = (x) => {
    const s = String(x);
    const out = new Set([x]);
    for (let i = 0; i < s.length; i++) {
      for (let j = i + 1; j < s.length; j++) {
        const t = s.split("");
        [t[i], t[j]] = [t[j], t[i]];
        out.add(Number(t.join("")));
      }
    }
    return out;
  };

  let count = 0;
  const seen = new Map();
  const holders = new Map();
  for (const x of nums) {
    const reachable = reach(x);
    const earlier = new Set();
    for (const z of reachable) {
      const list = holders.get(z);
      if (list) for (const v of list) earlier.add(v);
    }
    for (const v of earlier) count += seen.get(v);
    seen.set(x, (seen.get(x) || 0) + 1);
    for (const z of reachable) {
      if (!holders.has(z)) holders.set(z, []);
      holders.get(z).push(x);
    }
  }
  return count;
}
