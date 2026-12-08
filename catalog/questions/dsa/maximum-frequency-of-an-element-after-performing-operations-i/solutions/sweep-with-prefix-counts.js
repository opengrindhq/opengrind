/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} numOperations
 * @return {number}
 */
function maxFrequency(nums, k, numOperations) {
    let top = 0, lowest = Infinity;
    for (const v of nums) {
        if (v > top) top = v;
        if (v < lowest) lowest = v;
    }
    const count = new Array(top + 1).fill(0);
    for (const v of nums) count[v]++;
    // atMost[v] is how many elements are at most v.
    const atMost = new Array(top + 1).fill(0);
    let running = 0;
    for (let v = 0; v <= top; v++) {
        running += count[v];
        atMost[v] = running;
    }
    let best = 0;
    for (let target = lowest - k; target <= top + k; target++) {
        const high = Math.min(target + k, top);
        if (high < 0) continue;
        const below = target - k - 1;
        const window = atMost[high] - (below >= 0 ? atMost[below] : 0);
        const equal = target >= 0 && target <= top ? count[target] : 0;
        best = Math.max(best, Math.min(equal + numOperations, window));
    }
    return best;
}
