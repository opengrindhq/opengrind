function findMin(nums) {
    let smallest = nums[0];
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        if (value < smallest) {
            smallest = value;
        }
    }
    return smallest;
}
