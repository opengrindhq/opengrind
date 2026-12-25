/**
 * @param {number[]} candyType
 * @return {number}
 */
function distributeCandies(candyType) {
    const half = Math.floor(candyType.length / 2); // how many candies she eats
    const ordered = [...candyType].sort((a, b) => a - b); // a sorted copy: equal types end up side by side
    let types = 1; // the first candy starts the first type
    for (let i = 1; i < ordered.length; i++) {
        const before = ordered[i - 1];
        const value = ordered[i];
        if (value !== before) {
            types += 1;
        }
    }
    return Math.min(types, half);
}
