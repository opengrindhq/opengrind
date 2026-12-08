function sortAdjacentPairs(nums) {
    const result = nums.slice();
    for (let i = 0; i + 1 < result.length; i += 2) {
        if (result[i] > result[i + 1]) {
            [result[i], result[i + 1]] = [result[i + 1], result[i]];
        }
    }
    return result;
}
