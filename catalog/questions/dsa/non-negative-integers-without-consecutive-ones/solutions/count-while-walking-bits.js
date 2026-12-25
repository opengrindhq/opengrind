/**
 * @param {number} n
 * @return {number}
 */
function findIntegers(n) {
    const length = n.toString(2).length;
    // ways[k]: how many patterns of k bits have no two 1s side by side.
    const ways = [1, 2];
    while (ways.length <= length) {
        const size = ways.length;
        const starts0 = ways[size - 1]; // a 0, then any shorter pattern
        const starts10 = ways[size - 2]; // a 1 needs a 0 after it, then any pattern of what is left
        ways.push(starts0 + starts10);
    }
    let total = 0;
    for (let index = 0; index < length; index++) {
        const shift = length - index - 1; // how many bits are below this one
        const bit = (n >> shift) & 1;
        if (bit === 1) {
            // A 0 here makes the number smaller than n, so the bits below are free.
            const added = ways[shift];
            total += added;
            // Two 1s in a row: nothing that still matches n can count, n included.
            if (index > 0 && ((n >> (shift + 1)) & 1) === 1) return total;
        }
    }
    total += 1; // every bit matched without a pair of 1s, so n itself counts
    return total;
}
