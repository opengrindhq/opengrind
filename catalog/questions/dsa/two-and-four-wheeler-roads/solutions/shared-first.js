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
  const tree = n - 1; // roads that link all n cities for one kind of vehicle
  const apart = countGroups(shared, n); // groups the type 3 roads leave
  const both = n - apart; // type 3 roads that serve both kinds
  const kept = tree + tree - both;
  return roads.length - kept;
}

function findRoot(p, city) {
  while (p[city] !== city) {
    p[city] = p[p[city]];
    city = p[city];
  }
  return city;
}

function unite(p, a, b) {
  p[findRoot(p, a)] = findRoot(p, b);
}

function countGroups(p, n) {
  let c = 0;
  for (let i = 1; i <= n; i++) if (findRoot(p, i) === i) c++;
  return c;
}
