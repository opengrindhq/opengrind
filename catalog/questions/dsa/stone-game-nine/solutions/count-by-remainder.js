/**
 * @param {number[]} stones
 * @return {boolean}
 */
function aliceWins(stones) {
  const counts = [0, 0, 0];
  for (const value of stones) counts[value % 3]++;
  const [zeros, ones, twos] = counts;
  if (zeros % 2 === 0) return ones >= 1 && twos >= 1;
  return Math.abs(ones - twos) > 2;
}
