function powerOfTwoSubarrays(nums) {
    const result = [];
    for (let start = 0; start < nums.length; start++) {
        let total = 0;
        for (let end = start; end < nums.length; end++) {
            total += nums[end];
            if (total > 0 && (total & (total - 1)) === 0) result.push([start, end]);
        }
    }
    return result;
}
