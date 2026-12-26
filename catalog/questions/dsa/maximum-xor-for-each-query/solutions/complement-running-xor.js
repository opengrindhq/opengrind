function getMaximumXor(nums, maximumBit) {
    const mask = (1 << maximumBit) - 1;
    let current = 0;
    for (const x of nums) current ^= x;
    const answers = [];
    for (let i = nums.length - 1; i >= 0; i--) {
        const best = current ^ mask;
        answers.push(best);
        current ^= nums[i];
    }
    return answers;
}
