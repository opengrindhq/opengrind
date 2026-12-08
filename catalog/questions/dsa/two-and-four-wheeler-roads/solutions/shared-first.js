function maxRemovableRoads(n, roads) {
  const shared = [], two = [], four = [];
  for (let i = 0; i <= n; i++) {
    shared.push(i);
    two.push(i);
    four.push(i);
  }
  for (const [x, y, z] of roads) {
    if (z === 3) unite(shared, x, y);
    if (z !== 2) unite(two, x, y);
    if (z !== 1) unite(four, x, y);
  }
  if (countGroups(two, n) > 1 || countGroups(four, n) > 1) return -1;
  const kept = n - 2 + countGroups(shared, n);
  return roads.length - kept;
}

function findRoot(p, x) {
  while (p[x] !== x) {
    p[x] = p[p[x]];
    x = p[x];
  }
  return x;
}

function unite(p, a, b) {
  p[findRoot(p, a)] = findRoot(p, b);
}

function countGroups(p, n) {
  let c = 0;
  for (let i = 1; i <= n; i++) if (findRoot(p, i) === i) c++;
  return c;
}
