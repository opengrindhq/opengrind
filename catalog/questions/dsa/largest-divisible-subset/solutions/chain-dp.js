/**
 * @param {number[]} nums
 * @return {number[]}
 */
function largestDivisibleSubset(nums) {
    const sorted = [...nums].sort((a, b) => a - b);
    const n = sorted.length;
    const size = new Array(n).fill(1);
    const prev = new Array(n).fill(-1);
    let best = 0;
    for (let i = 0; i < n; i++) {
        // A smaller value can only divide a larger one, so only earlier values are candidates.
        for (let j = 0; j < i; j++) {
            if (sorted[i] % sorted[j] === 0 && size[j] + 1 > size[i]) {
                size[i] = size[j] + 1;
                prev[i] = j;
            }
        }
        if (size[i] > size[best]) best = i;
    }
    const chain = [];
    for (let i = best; i !== -1; i = prev[i]) {
        chain.push(sorted[i]);
    }
    return chain.reverse();
}
