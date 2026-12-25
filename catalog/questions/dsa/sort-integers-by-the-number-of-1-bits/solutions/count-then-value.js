/**
 * @param {number[]} arr
 * @return {number[]}
 */
function sortByBits(arr) {
    const countOnes = x => {
        let ones = 0;
        while (x > 0) {
            ones += x & 1;
            x >>= 1;
        }
        return ones;
    };
    // Fewer 1 bits first; on a tie, the smaller value first.
    const ranked = [...arr].sort((a, b) => (countOnes(a) - countOnes(b)) || (a - b));
    return ranked;
}
