function countCompleteSubarrays(nums) {
    const n = nums.length;
    const need = new Set(nums).size;
    const counts = new Map();
    let total = 0;
    let end = 0;
    for (let start = 0; start < n; start++) {
        while (end < n && counts.size < need) {
            counts.set(nums[end], (counts.get(nums[end]) || 0) + 1);
            end++;
        }
        if (counts.size < need) break;
        const first = end - 1;  // where the shortest complete stretch from start ends; every later end works too
        const works = n - first;
        total += works;
        const leaving = nums[start];
        const left = counts.get(leaving) - 1;
        if (left === 0) counts.delete(leaving);
        else counts.set(leaving, left);
    }
    return total;
}
