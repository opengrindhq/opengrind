function maxDistance(colors) {
  const n = colors.length;
  let best = 0;
  for (let j = n - 1; j >= 0; j--) {
    if (colors[j] !== colors[0]) {
      const gap = j;
      best = Math.max(best, gap);
      break;
    }
  }
  for (let i = 0; i < n; i++) {
    if (colors[i] !== colors[n - 1]) {
      const gap = n - 1 - i;
      best = Math.max(best, gap);
      break;
    }
  }
  return best;
}
