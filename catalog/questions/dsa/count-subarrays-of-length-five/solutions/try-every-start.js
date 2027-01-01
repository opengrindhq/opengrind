function countSubarrays(nums) {
    let count = 0;
    for (let start = 0; start < nums.length; start++) {
        const end = start + 4;
        if (end < nums.length) {
            count++;
        }
    }
    return count;
}
