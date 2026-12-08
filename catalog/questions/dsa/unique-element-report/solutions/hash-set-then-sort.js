function distinctReport(nums) {
    const distinct = [...new Set(nums)].sort((a, b) => a - b);
    return [distinct.length, ...distinct];
}
