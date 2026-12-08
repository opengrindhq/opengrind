/**
 * @param {number[]} arr
 * @return {number[]}
 */
function sortByBits(arr) {
    const ones = x => {
        let count = 0;
        while (x > 0) {
            count += x & 1;
            x >>= 1;
        }
        return count;
    };
    return [...arr].sort((a, b) => (ones(a) - ones(b)) || (a - b));
}
