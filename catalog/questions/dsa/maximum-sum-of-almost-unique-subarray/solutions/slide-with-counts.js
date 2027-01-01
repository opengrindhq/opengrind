function maxSum(nums, m, k) {
    const counts = new Map(); // each value in the window -> how many copies are inside
    let total = 0, best = 0;
    for (let i = 0; i < nums.length; i++) {
        const joining = nums[i];
        counts.set(joining, (counts.get(joining) || 0) + 1);
        total += joining;
        if (i >= k) {
            const old = i - k; // the position that leaves
            const leaving = nums[old];
            total -= leaving;
            counts.set(leaving, counts.get(leaving) - 1);
            if (counts.get(leaving) === 0) counts.delete(leaving); // the last copy left
        }
        if (i >= k - 1) {
            const distinct = counts.size;
            if (distinct >= m) best = Math.max(best, total);
        }
    }
    return best;
}
