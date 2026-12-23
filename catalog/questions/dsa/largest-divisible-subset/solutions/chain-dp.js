/**
 * @param {number[]} nums
 * @return {number[]}
 */
function largestDivisibleSubset(nums) {
    const values = [...nums].sort((a, b) => a - b);
    const n = values.length;
    // size[i] is how many values the largest set ending at values[i] holds.
    // prev[i] is the position of the value just before it in that set, or -1.
    const size = new Array(n).fill(1);
    const prev = new Array(n).fill(-1);
    let best = 0, bestSize = 0;
    for (let i = 0; i < n; i++) {
        // Only a smaller value can divide values[i]. Find the one whose set is largest.
        let before = -1, beforeSize = 0;
        for (let j = 0; j < i; j++) {
            if (values[i] % values[j] === 0) {
                if (size[j] > beforeSize) {
                    before = j;
                    beforeSize = size[j];
                }
            }
        }
        size[i] = beforeSize + 1;
        prev[i] = before;
        if (size[i] > bestSize) {
            best = i;
            bestSize = size[i];
        }
    }
    // Walk back from the end of the largest set.
    const chain = [];
    for (let at = best; at !== -1; at = prev[at]) {
        chain.push(values[at]);
    }
    return chain.reverse();
}
