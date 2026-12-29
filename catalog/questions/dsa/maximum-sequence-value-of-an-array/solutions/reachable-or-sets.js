/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxValue(nums, k) {
    const n = nums.length;
    const left = reachable(nums, k);
    const right = reachable(nums.slice().reverse(), k);
    let best = 0;
    for (let p = 0; p + 1 < n; p++) {
        const aSet = left[p];
        const bSet = right[n - p - 2];
        for (let a = 0; a < 128; a++) {
            if (!aSet[a]) continue;
            for (let b = 0; b < 128; b++) {
                if (bSet[b]) best = Math.max(best, a ^ b);
            }
        }
    }
    return best;
}

// out[i][v] is true when some k elements chosen from seq[0..i] have OR v.
function reachable(seq, k) {
    const reach = [];
    for (let c = 0; c <= k; c++) reach.push(new Array(128).fill(false));
    reach[0][0] = true;
    const out = [];
    for (const x of seq) {
        for (let c = k; c >= 1; c--) {
            for (let v = 0; v < 128; v++) {
                if (reach[c - 1][v]) reach[c][v | x] = true;
            }
        }
        out.push(reach[k].slice());
    }
    return out;
}
