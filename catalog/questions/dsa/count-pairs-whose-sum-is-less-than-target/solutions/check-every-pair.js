function countPairs(nums, target) {
    let count = 0;
    for (let i = 0; i < nums.length; i++) {
        for (let j = i + 1; j < nums.length; j++) {
            const pairSum = nums[i] + nums[j];
            if (pairSum < target) {
                count++;
            }
        }
    }
    return count;
}
