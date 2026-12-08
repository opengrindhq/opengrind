function stonePileResult(aliceValues, bobValues) {
  const n = aliceValues.length;
  const order = Array.from({ length: n }, (_, i) => i);
  order.sort((x, y) => aliceValues[y] + bobValues[y] - (aliceValues[x] + bobValues[x]));
  let difference = 0;
  for (let turn = 0; turn < n; turn++) {
    const i = order[turn];
    if (turn % 2 === 0) {
      difference += aliceValues[i];
    } else {
      difference -= bobValues[i];
    }
  }
  return Math.sign(difference);
}
