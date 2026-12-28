function checkArray(nums, k) {
    const n = nums.length;
    // ends[i]: how many blocks stop just before position i (they started k positions earlier).
    const ends = new Array(n + 1).fill(0);
    let cur = 0;
    for (let i = 0; i < n; i++) {
        const covering = cur - ends[i];
        const need = nums[i] - covering;
        if (need < 0) return false;
        if (need > 0) {
            if (i + k > n) return false;
            ends[i + k] += need;
        }
        cur = covering + need;
    }
    return true;
}
