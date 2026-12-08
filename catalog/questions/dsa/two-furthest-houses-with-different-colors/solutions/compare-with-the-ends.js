function maxDistance(colors) {
  const n = colors.length;
  let best = 0;
  for (let j = n - 1; j >= 0; j--) {
    if (colors[j] !== colors[0]) {
      best = Math.max(best, j);
      break;
    }
  }
  for (let i = 0; i < n; i++) {
    if (colors[i] !== colors[n - 1]) {
      best = Math.max(best, n - 1 - i);
      break;
    }
  }
  return best;
}
