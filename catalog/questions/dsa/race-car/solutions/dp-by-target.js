function racecar(target) {
  const best = new Array(target + 1).fill(0);
  for (let i = 1; i <= target; i++) {
    const k = i.toString(2).length;
    if (i === (1 << k) - 1) {
      best[i] = k;
      continue;
    }
    best[i] = k + 1 + best[(1 << k) - 1 - i];
    for (let j = 0; j < k - 1; j++) {
      const back = (1 << (k - 1)) - (1 << j);
      best[i] = Math.min(best[i], k + j + 1 + best[i - back]);
    }
  }
  return best[target];
}
