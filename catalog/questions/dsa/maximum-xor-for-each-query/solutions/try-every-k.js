function getMaximumXor(nums, maximumBit) {
    const limit = 1 << maximumBit;
    let current = 0;
    for (const x of nums) current ^= x;
    const answers = [];
    for (let i = 0; i < nums.length; i++) {
        let best = 0;
        for (let k = 1; k < limit; k++) {
            if ((current ^ k) > (current ^ best)) best = k;
        }
        answers.push(best);
        current ^= nums[nums.length - 1 - i];
    }
    return answers;
}
