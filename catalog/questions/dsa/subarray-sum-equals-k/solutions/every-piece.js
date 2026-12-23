function subarraySum(nums, k) {
    let count = 0;
    for (let start = 0; start < nums.length; start++) {
        let total = 0;
        for (let end = start; end < nums.length; end++) {
            total += nums[end];  // the sum of the piece from start to end
            if (total === k) count++;
        }
    }
    return count;
}
