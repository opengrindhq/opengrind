/**
 * @param {number[]} candyType
 * @return {number}
 */
function distributeCandies(candyType) {
    const half = Math.floor(candyType.length / 2); // how many candies she eats
    const types = new Set(); // each type once, however many candies have it
    for (const candy of candyType) {
        types.add(candy);
    }
    return Math.min(types.size, half);
}
