function racecar(target) {
  const best = new Array(target + 1).fill(0); // best[i]: instructions in the shortest program for distance i
  for (let i = 1; i <= target; i++) {
    const k = i.toString(2).length;
    let spot = (1 << k) - 1; // k accelerations stop here, at i or just past it
    let rest = spot - i;
    if (rest === 0) {
      best[i] = k;
      continue;
    }
    // Overshoot: k A's to spot, one R, then drive back the rest.
    let used = k + 1;
    let cost = used + best[rest];
    best[i] = cost;
    // Stop short: k - 1 A's, R, j A's backward, R, then drive on for the rest.
    for (let j = 0; j < k - 1; j++) {
      const land = (1 << (k - 1)) - 1;
      const back = (1 << j) - 1;
      spot = land - back;
      rest = i - spot;
      used = k - 1 + 1 + j + 1;
      cost = used + best[rest];
      best[i] = Math.min(best[i], cost);
    }
  }
  return best[target];
}
