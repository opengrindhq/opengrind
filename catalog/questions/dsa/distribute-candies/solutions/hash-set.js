/**
 * @param {number[]} candyType
 * @return {number}
 */
function distributeCandies(candyType) {
    const types = new Set(candyType);
    return Math.min(types.size, Math.floor(candyType.length / 2));
}
