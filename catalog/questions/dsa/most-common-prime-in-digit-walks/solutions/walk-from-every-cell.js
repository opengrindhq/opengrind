function mostCommonPrime(mat) {
  const rows = mat.length, cols = mat[0].length;
  const counts = new Map();
  for (let r = 0; r < rows; r++)
    for (let c = 0; c < cols; c++)
      for (let dr = -1; dr <= 1; dr++)
        for (let dc = -1; dc <= 1; dc++) {
          if (dr === 0 && dc === 0) continue;
          let value = 0, y = r, x = c;
          while (y >= 0 && y < rows && x >= 0 && x < cols) {
            value = value * 10 + mat[y][x];
            y += dr;
            x += dc;
            let prime = value > 10;
            for (let d = 2; prime && d * d <= value; d++) if (value % d === 0) prime = false;
            if (prime) counts.set(value, (counts.get(value) || 0) + 1);
          }
        }
  let best = -1, bestCount = 0;
  for (const [p, k] of counts) {
    if (k > bestCount || (k === bestCount && p > best)) {
      best = p;
      bestCount = k;
    }
  }
  return best;
}
