/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function waysToPartition(nums, k) {
    const n = nums.length;

    // sums[p] is the sum of the first p elements, so sums[n] is the total.
    const sumsBefore = (arr) => {
        const sums = [0];
        for (const x of arr) sums.push(sums[sums.length - 1] + x);
        return sums;
    };

    const workingSplits = (sums) => {
        const working = [];
        for (let p = 1; p < n; p++) {
            if (2 * sums[p] === sums[n]) working.push(p);
        }
        return working;
    };

    const before = sumsBefore(nums);
    let working = workingSplits(before);
    let best = working.length;
    for (let i = 0; i < n; i++) {
        const changed = nums.slice();
        changed[i] = k;
        const after = sumsBefore(changed);
        working = workingSplits(after);
        best = Math.max(best, working.length);
    }
    return best;
}
