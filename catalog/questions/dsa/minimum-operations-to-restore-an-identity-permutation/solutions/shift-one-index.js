function operationsToIdentity(n) {
  const m = n - 1;
  let steps = 1;
  let index = 2 % m;
  while (index !== 1 % m) {
    index = (index * 2) % m;
    steps++;
  }
  return steps;
}
