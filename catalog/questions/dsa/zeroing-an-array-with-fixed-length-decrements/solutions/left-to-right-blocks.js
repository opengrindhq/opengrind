function checkArray(nums, k) {
    const n = nums.length;
    const ends = new Array(n + 1).fill(0);
    let cur = 0;
    for (let i = 0; i < n; i++) {
        cur -= ends[i];
        const need = nums[i] - cur;
        if (need < 0) return false;
        if (need > 0) {
            if (i + k > n) return false;
            cur += need;
            ends[i + k] += need;
        }
    }
    return true;
}
