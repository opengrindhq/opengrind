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
    for (let j = 0; j < n; j++) {
        before[j + 1] = before[j] + nums[j];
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
        const newTotal = total + delta;
        let foundBehind = 0;
        let foundAhead = 0;
        // Split points before element i keep their sums, so they need half of the new total as it is.
        if (newTotal % 2 === 0) {
            const needBehind = newTotal / 2;
            foundBehind = behind.get(needBehind) || 0;
        }
        // Split points after element i will move by delta. before + delta = (total + delta) / 2 gives this need.
        if ((total - delta) % 2 === 0) {
            const needAhead = (total - delta) / 2;
            foundAhead = ahead.get(needAhead) || 0;
        }
        const ways = foundBehind + foundAhead;
        best = Math.max(best, ways);
    }
    return best;
}
