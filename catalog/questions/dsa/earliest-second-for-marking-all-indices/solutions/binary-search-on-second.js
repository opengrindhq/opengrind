/**
 * @param {number[]} nums
 * @param {number[]} changeIndices
 * @return {number}
 */
function earliestSecondToMarkIndices(nums, changeIndices) {
    const m = changeIndices.length;
    if (!feasible(nums, changeIndices, m)) return -1;
    let low = 1, high = m;
    while (low < high) {
        const middle = Math.floor((low + high) / 2);
        if (feasible(nums, changeIndices, middle)) {
            high = middle;
        } else {
            low = middle + 1;
        }
    }
    return low;
}

function feasible(nums, changeIndices, limit) {
    const n = nums.length;
    // last[p] is the latest second up to limit that lists position p, or 0 if none does.
    const last = new Array(n + 1).fill(0);
    for (let second = 1; second <= limit; second++) last[changeIndices[second - 1]] = second;
    const marks = [];
    for (let p = 1; p <= n; p++) {
        if (last[p] === 0) return false;
        marks.push([last[p], p]);
    }
    marks.sort((a, b) => a[0] - b[0]);
    let total = 0;
    for (let done = 0; done < marks.length; done++) {
        total += nums[marks[done][1] - 1];
        if (total > marks[done][0] - 1 - done) return false;
    }
    return true;
}
