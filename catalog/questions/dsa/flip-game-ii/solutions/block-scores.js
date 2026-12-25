function canWin(currentState) {
  const size = currentState.length;
  const score = [0, 0];
  for (let n = 2; n <= size; n++) {
    const reachable = new Set();
    for (let i = 0; i + 2 <= n; i++) {
      const rest = n - 2 - i;
      const left = score[i];
      const right = score[rest];
      const together = left ^ right;
      reachable.add(together);
    }
    let value = 0;
    while (reachable.has(value)) value++;
    score.push(value);
  }

  let total = 0;
  let block = 0;
  for (const c of currentState) {
    if (c === "+") {
      block++;
    } else {
      const worth = score[block];
      total ^= worth;
      block = 0;
    }
  }
  const worth = score[block];
  total ^= worth;
  return total !== 0;
}
