function moveZeroes(nums) {
    const values = [];
    for (let read = 0; read < nums.length; read++) {
        if (nums[read] !== 0) values.push(nums[read]);
    }
    while (values.length < nums.length) values.push(0);
    for (let i = 0; i < nums.length; i++) nums[i] = values[i];
}
