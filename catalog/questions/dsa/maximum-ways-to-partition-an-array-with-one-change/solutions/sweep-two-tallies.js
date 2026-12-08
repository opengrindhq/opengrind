/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function waysToPartition(nums, k) {
    const n = nums.length;
    let total = 0;
    for (const x of nums) {
        total += x;
    }
    // before[p] is the sum of the first p elements.
    const before = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        before[i + 1] = before[i] + nums[i];
    }
    const ahead = new Map();
    const behind = new Map();
    const bump = (m, key, d) => m.set(key, (m.get(key) || 0) + d);
    for (let p = 1; p < n; p++) {
        bump(ahead, before[p], 1);
    }
    let best = 0;
    for (let p = 1; p < n; p++) {
        if (2 * before[p] === total) best++;
    }
    for (let i = 0; i < n; i++) {
        if (i > 0) {
            bump(ahead, before[i], -1);
            bump(behind, before[i], 1);
        }
        const delta = k - nums[i];
        let ways = 0;
        const s = total + delta;
        if (s % 2 === 0) ways += behind.get(s / 2) || 0;
        const t = total - delta;
        if (t % 2 === 0) ways += ahead.get(t / 2) || 0;
        best = Math.max(best, ways);
    }
    return best;
}
