function maxDistance(colors) {
  const n = colors.length;
  let best = 0;
  for (let i = 0; i < n; i++) {
    let widest = 0;
    for (let j = i + 1; j < n; j++) {
      if (colors[i] !== colors[j]) {
        widest = j - i;
        best = Math.max(best, widest);
      }
    }
  }
  return best;
}
