function decompressRleList(nums) {
    const result = [];
    for (let i = 0; i + 1 < nums.length; i += 2) {
        const count = nums[i], value = nums[i + 1];
        for (let k = 0; k < count; k++) result.push(value);
    }
    return result;
}
