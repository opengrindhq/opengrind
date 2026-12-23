function singleNonDuplicate(nums) {
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        let count = 0;
        for (const other of nums) {
            if (other === value) count++;
        }
        if (count === 1) return value;
    }
    return nums[nums.length - 1];
}
