/**
 * @param {number[]} arr
 * @param {number} m
 * @return {number}
 */
function findLatestStep(arr, m) {
    const n = arr.length;
    // length[i] is only read at the two ends of a run, where it holds that run's size.
    const length = new Array(n + 2).fill(0);
    let exact = 0;
    let last = -1;
    for (let step = 1; step <= n; step++) {
        const pos = arr[step - 1];
        const left = length[pos - 1];
        const right = length[pos + 1];
        if (left === m) exact--;
        if (right === m) exact--;
        const total = left + right + 1;
        length[pos - left] = total;
        length[pos + right] = total;
        if (total === m) exact++;
        if (exact > 0) last = step;
    }
    return last;
}
