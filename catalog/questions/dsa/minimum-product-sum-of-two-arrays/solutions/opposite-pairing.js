/**
 * @param {number[]} a
 * @param {number[]} b
 * @return {number}
 */
function minProductSum(a, b) {
    // Only which values meet matters, so work on sorted copies and leave b as given.
    const smallFirst = [...a].sort((x, y) => x - y);
    const largeFirst = [...b].sort((x, y) => y - x);
    let total = 0;
    for (let i = 0; i < smallFirst.length; i++) {
        const product = smallFirst[i] * largeFirst[i];
        total += product;
    }
    return total;
}
