function minXor(nums) {
    let best = Infinity;
    for (let i = 0; i < nums.length - 1; i++) {
        for (let j = i + 1; j < nums.length; j++) {
            const value = nums[i] ^ nums[j];
            if (value < best) {
                best = value;
            }
        }
    }
    return best;
}
