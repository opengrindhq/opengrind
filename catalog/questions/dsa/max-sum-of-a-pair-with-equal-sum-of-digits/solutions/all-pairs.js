function digitSum(x) {
    let s = 0;
    for (let v = x; v > 0; v = Math.floor(v / 10)) s += v % 10;
    return s;
}

function maximumSum(nums) {
    let best = -1;
    const n = nums.length;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const leftSum = digitSum(nums[i]);
            const rightSum = digitSum(nums[j]);
            if (leftSum === rightSum) {
                const total = nums[i] + nums[j];
                best = Math.max(best, total);
            }
        }
    }
    return best;
}
