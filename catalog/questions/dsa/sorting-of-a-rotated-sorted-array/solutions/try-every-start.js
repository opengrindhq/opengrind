function sortRotated(nums) {
    const n = nums.length;
    for (let start = 0; start < n; start++) {
        const out = nums.slice(start).concat(nums.slice(0, start));
        let drop = 0;
        for (let i = 1; i < n; i++) {
            const before = out[i - 1];
            const value = out[i];
            if (value < before) {
                drop = i;
                break;
            }
        }
        if (drop === 0) {
            return out;
        }
    }
    return nums.slice();
}
