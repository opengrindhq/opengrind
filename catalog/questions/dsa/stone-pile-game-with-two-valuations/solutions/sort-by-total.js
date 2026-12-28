function stonePileResult(aliceValues, bobValues) {
  const n = aliceValues.length;
  const swings = [];
  for (let i = 0; i < n; i++) {
    const up = aliceValues[i]; // how the lead moves if Alice takes stone i
    const down = -bobValues[i]; // and how it moves if Bob does
    const swing = up - down;
    swings.push(swing);
  }

  const order = Array.from({ length: n }, (_, i) => i);
  order.sort((x, y) => swings[y] - swings[x]);
  let lead = 0; // Alice's points minus Bob's
  for (let turn = 0; turn < n; turn++) {
    const stone = order[turn];
    if (turn % 2 === 0) {
      lead += aliceValues[stone];
    } else {
      lead -= bobValues[stone];
    }
  }
  return Math.sign(lead);
}
