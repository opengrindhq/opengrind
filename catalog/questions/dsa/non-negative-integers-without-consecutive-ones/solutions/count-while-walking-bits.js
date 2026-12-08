/**
 * @param {number} n
 * @return {number}
 */
function findIntegers(n) {
    const length = n.toString(2).length;
    // ways[k]: binary strings of length k with no two 1s side by side.
    const ways = [1, 2];
    while (ways.length <= length) {
        ways.push(ways[ways.length - 1] + ways[ways.length - 2]);
    }
    let total = 0;
    for (let index = 0; index < length; index++) {
        const shift = length - index - 1;
        if ((n >> shift) & 1) {
            // Put a 0 here. The bits below it are free, as long as they have no two 1s side by side.
            total += ways[shift];
            // Matching this 1 would need the previous bit of n to be 0, so the walk ends here.
            if (index > 0 && ((n >> (shift + 1)) & 1)) return total;
        }
    }
    // Every bit of n was matched without a clash, so n itself qualifies.
    return total + 1;
}
