function decompressRleList(nums) {
    const result = [];
    for (let i = 0; i + 1 < nums.length; i += 2) {
        const freq = nums[i], val = nums[i + 1];
        for (let k = 0; k < freq; k++) result.push(val);
    }
    return result;
}
