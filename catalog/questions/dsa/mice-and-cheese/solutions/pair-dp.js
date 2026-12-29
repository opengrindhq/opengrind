function miceAndCheese(reward1, reward2, k) {
  const NEG = -Infinity;
  // best[j]: the best total so far when exactly j cheeses went to the first mouse.
  const best = new Array(k + 1).fill(NEG);
  best[0] = 0;
  for (let cheese = 0; cheese < reward1.length; cheese++) {
    const a = reward1[cheese];
    const b = reward2[cheese];
    // Go down through j, so best[j - 1] is still from before this cheese.
    for (let j = k; j >= 0; j--) {
      const first = j > 0 ? best[j - 1] + a : NEG;
      const second = best[j] + b;
      const kept = Math.max(first, second);
      best[j] = kept;
    }
  }
  return best[k];
}
