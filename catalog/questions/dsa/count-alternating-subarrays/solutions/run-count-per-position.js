function countAlternatingSubarrays(nums) {
    let total = 0;
    let run = 0;
    for (let i = 0; i < nums.length; i++) {
        if (i > 0 && nums[i] !== nums[i - 1]) {
            run++;
        } else {
            run = 1;
        }
        total += run;
    }
    return total;
}
