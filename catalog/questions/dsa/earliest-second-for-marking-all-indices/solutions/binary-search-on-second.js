/**
 * @param {number[]} nums
 * @param {number[]} changeIndices
 * @return {number}
 */
function earliestSecondToMarkIndices(nums, changeIndices) {
    const m = changeIndices.length;
    if (!workFits(nums, lastListings(changeIndices, nums.length, m))) return -1;
    let low = 1, high = m;
    while (low < high) {
        const middle = Math.floor((low + high) / 2);
        const last = lastListings(changeIndices, nums.length, middle);
        const fits = workFits(nums, last);
        if (fits) {
            high = middle;
        } else {
            low = middle + 1;
        }
    }
    return low;
}

function lastListings(changeIndices, n, limit) {
    // last[p] is the latest second up to limit that lists position p, or 0 if none does.
    const last = new Array(n + 1).fill(0);
    for (let second = 1; second <= limit; second++) last[changeIndices[second - 1]] = second;
    return last;
}

function workFits(nums, last) {
    const n = nums.length;
    const marks = [];
    for (let p = 1; p <= n; p++) {
        if (last[p] === 0) return false;
        marks.push([last[p], p]);
    }
    marks.sort((a, b) => a[0] - b[0]);
    let total = 0;
    for (let done = 0; done < n; done++) {
        const [markSecond, position] = marks[done];
        const need = nums[position - 1];
        total += need;
        // The seconds before this mark, less the ones used by earlier marks.
        const free = markSecond - 1 - done;
        if (total > free) return false;
    }
    return true;
}
