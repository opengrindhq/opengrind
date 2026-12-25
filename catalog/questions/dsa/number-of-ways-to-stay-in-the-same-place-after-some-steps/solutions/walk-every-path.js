function numWays(steps, arrLen) {
  const MOD = 1000000007;

  // How many walks from cell pos, with left steps still to make, end on cell 0.
  function walk(pos, left) {
    if (left === 0) return pos === 0 ? 1 : 0;
    const stayed = walk(pos, left - 1);
    let wentLeft = 0;
    if (pos > 0) wentLeft = walk(pos - 1, left - 1);
    let wentRight = 0;
    if (pos + 1 < arrLen) wentRight = walk(pos + 1, left - 1);
    const ways = (stayed + wentLeft + wentRight) % MOD;
    return ways;
  }

  const answer = walk(0, steps);
  return answer;
}
