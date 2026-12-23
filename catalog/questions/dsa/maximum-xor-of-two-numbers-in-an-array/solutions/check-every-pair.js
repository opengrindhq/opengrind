function findMaximumXor(nums) {
    let best = 0;
    for (let i = 0; i < nums.length; i++) {
        for (let j = i; j < nums.length; j++) {
            const value = nums[i] ^ nums[j];  // a 1 in every place where the two numbers differ
            best = Math.max(best, value);
        }
    }
    return best;
}
