function minOperations(nums, k) {
    let count = 0;
    for (const value of nums) {
        if (value < k) {
            count++;
        }
    }
    return count;
}
