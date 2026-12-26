/**
 * @param {number[]} nums
 * @param {number} p
 * @return {number}
 */
function minimizeMax(nums, p) {
    const values = [...nums].sort((a, b) => a - b);
    const inf = Infinity; // too few values for that many pairs
    // row[k] is the smallest widest gap that k pairs can have, using only the first i sorted values.
    let older = [0, ...new Array(p).fill(inf)]; // the first 0 values
    let prior = [...older]; // the first 1 value
    for (let i = 2; i <= values.length; i++) {
        const left = values[i - 2];
        const right = values[i - 1];
        const gap = right - left;
        const row = [0, ...new Array(p).fill(inf)];
        for (let k = 1; k <= p; k++) {
            const skip = prior[k]; // the newest value stays alone
            const before = older[k - 1]; // or it pairs with the value before it, on top of k - 1 pairs
            const widest = Math.max(before, gap);
            row[k] = Math.min(skip, widest);
        }
        older = prior;
        prior = row;
    }
    return prior[p];
}
