function findMinimum(nums) {
    let answer = nums[0];
    for (let i = 0; i < nums.length; i++) {
        // Move j along until it meets a value smaller than nums[i], or runs off the end.
        let j = 0;
        while (j < nums.length && nums[j] >= nums[i]) {
            j++;
        }
        if (j === nums.length) { // nothing is smaller than nums[i]
            answer = nums[i];
            break;
        }
    }
    return answer;
}
