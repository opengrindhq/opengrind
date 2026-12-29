function sortRotated(nums) {
    const n = nums.length;
    let start = 0;
    for (let i = 1; i < n; i++) {
        const before = nums[i - 1];
        const value = nums[i];
        if (value < before) {
            start = i;
            break;
        }
    }
    const out = [];
    for (let k = 0; k < n; k++) {
        const goal = start + k;
        const place = goal % n;
        const moved = nums[place];
        out.push(moved);
    }
    return out;
}
