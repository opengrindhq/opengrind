function numberOfCuts(n) {
  if (n === 1) {
    return 0;
  }
  const halfTurn = n / 2; // how many marks along the rim lie in half a turn
  const reached = new Array(n).fill(false);
  let cuts = 0;
  for (let mark = 0; mark < n; mark++) {
    if (reached[mark]) {
      continue;
    }
    cuts++;
    reached[mark] = true;
    const far = (mark + halfTurn) % n; // where this cut comes out if it runs straight across
    if (far === Math.floor(far)) {
      reached[far] = true;
    }
  }
  return cuts;
}
