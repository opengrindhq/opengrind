function stonePileResult(aliceValues, bobValues) {
  const n = aliceValues.length;
  const memo = new Map();

  // The mover's points minus the other player's, from the stones still in the pile, with best play.
  function lead(taken, aliceToMove) {
    if (memo.has(taken)) return memo.get(taken);
    const values = aliceToMove ? aliceValues : bobValues;
    let best = null;
    for (let i = 0; i < n; i++) {
      if ((taken >> i) & 1) continue;
      const gain = values[i];
      const reply = lead(taken | (1 << i), !aliceToMove); // the other player's lead after this take
      if (best === null || gain - reply > best) best = gain - reply;
    }
    if (best === null) best = 0; // no stones left
    memo.set(taken, best);
    return best;
  }

  return Math.sign(lead(0, true));
}
