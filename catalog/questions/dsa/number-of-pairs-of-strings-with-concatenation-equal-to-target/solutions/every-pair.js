function numOfPairs(nums, target) {
    let total = 0;
    for (let i = 0; i < nums.length; i++) {
        for (let j = 0; j < nums.length; j++) {
            if (i !== j) {
                const joined = nums[i] + nums[j];
                if (joined === target) total++;
            }
        }
    }
    return total;
}
