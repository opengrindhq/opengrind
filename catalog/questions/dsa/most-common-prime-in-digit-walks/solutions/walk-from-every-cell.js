const DIRECTIONS = [[-1, -1], [-1, 0], [-1, 1], [0, -1], [0, 1], [1, -1], [1, 0], [1, 1]];

// The smallest number from 2 up that divides value. A prime has only itself.
function smallestDivisor(value) {
  for (let d = 2; d * d <= value; d++) if (value % d === 0) return d;
  return value;
}

function mostCommonPrime(mat) {
  const rows = mat.length, cols = mat[0].length;
  const counts = new Map();
  for (let r = 0; r < rows; r++)
    for (let c = 0; c < cols; c++)
      for (const [dr, dc] of DIRECTIONS) {
        // A single digit is never above 10, so the first number to test has two digits.
        let value = mat[r][c], y = r + dr, x = c + dc;
        while (y >= 0 && y < rows && x >= 0 && x < cols) {
          value = value * 10 + mat[y][x];
          const divisor = smallestDivisor(value);
          if (divisor === value) {
            const times = (counts.get(value) || 0) + 1;
            counts.set(value, times);
          }
          y += dr;
          x += dc;
        }
      }
  // The most appearances first, then the larger prime.
  let best = -1, bestTimes = 0;
  for (const [prime, times] of counts)
    if (times > bestTimes || (times === bestTimes && prime > best)) {
      best = prime;
      bestTimes = times;
    }
  return best;
}
