function countAlternatingSubarrays(nums) {
    let total = 0;
    for (let start = 0; start < nums.length; start++) {
        let end = start;
        total++;
        while (end + 1 < nums.length && nums[end + 1] !== nums[end]) {
            end++;
            total++;
        }
    }
    return total;
}
