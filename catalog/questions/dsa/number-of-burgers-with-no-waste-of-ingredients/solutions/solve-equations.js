/**
 * @param {number} tomatoSlices
 * @param {number} cheeseSlices
 * @return {number[]}
 */
function numOfBurgers(tomatoSlices, cheeseSlices) {
  const t = tomatoSlices, c = cheeseSlices;
  if (t % 2 !== 0 || t < 2 * c || t > 4 * c) return [];
  const jumbo = (t - 2 * c) / 2;
  return [jumbo, c - jumbo];
}
