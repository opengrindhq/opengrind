function mostFrequent(nums, key) {
    const n = nums.length;
    let best = -1, most = 0;
    for (let t = 0; t < n; t++) {
        const value = nums[t];
        let count = 0;
        for (let i = 0; i < n - 1; i++) {  // the last number has nothing after it
            if (nums[i] === key && nums[i + 1] === value) {
                count++;
            }
        }
        if (count > most) {
            best = value;
            most = count;
        }
    }
    return best;
}
