/**
 * @param {number} tomatoSlices
 * @param {number} cheeseSlices
 * @return {number[]}
 */
function numOfBurgers(tomatoSlices, cheeseSlices) {
  // One cheese slice goes in each burger, so every try makes cheeseSlices burgers.
  for (let jumbo = 0; jumbo <= cheeseSlices; jumbo++) {
    const small = cheeseSlices - jumbo;
    const used = 4 * jumbo + 2 * small;
    if (used === tomatoSlices) return [jumbo, small];
  }
  return [];
}
