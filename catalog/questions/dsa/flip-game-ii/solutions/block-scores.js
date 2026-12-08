function canWin(currentState) {
  const len = currentState.length;
  const score = new Array(len + 1).fill(0);
  for (let n = 2; n <= len; n++) {
    const reachable = new Set();
    for (let i = 0; i + 2 <= n; i++) {
      reachable.add(score[i] ^ score[n - 2 - i]);
    }
    let value = 0;
    while (reachable.has(value)) value++;
    score[n] = value;
  }

  let total = 0;
  let block = 0;
  for (const c of currentState) {
    if (c === "+") {
      block++;
    } else {
      total ^= score[block];
      block = 0;
    }
  }
  total ^= score[block];
  return total !== 0;
}
