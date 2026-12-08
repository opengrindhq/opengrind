function sortTransformedArray(nums, a, b, c) {
    const f = (x) => a * x * x + b * x + c;
    const n = nums.length;
    const out = new Array(n);
    let left = 0, right = n - 1;
    if (a >= 0) {
        // The curve rises away from its turn, so the largest unplaced result is at an end. Fill from the back.
        let pos = n - 1;
        while (left <= right) {
            if (f(nums[left]) >= f(nums[right])) {
                out[pos--] = f(nums[left++]);
            } else {
                out[pos--] = f(nums[right--]);
            }
        }
    } else {
        // The curve falls away from its turn, so the smallest unplaced result is at an end. Fill from the front.
        let pos = 0;
        while (left <= right) {
            if (f(nums[left]) <= f(nums[right])) {
                out[pos++] = f(nums[left++]);
            } else {
                out[pos++] = f(nums[right--]);
            }
        }
    }
    return out;
}
