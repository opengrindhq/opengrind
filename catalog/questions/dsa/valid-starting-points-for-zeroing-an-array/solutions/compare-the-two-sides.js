function countValidSelections(nums) {
    const total = nums.reduce((a, b) => a + b, 0);
    let left = 0;
    let count = 0;
    for (const x of nums) {
        if (x === 0) {
            const right = total - left;
            if (left === right) {
                count += 2;
            } else if (Math.abs(left - right) === 1) {
                count += 1;
            }
        }
        left += x;
    }
    return count;
}
