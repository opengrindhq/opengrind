function sortTransformedArray(nums, a, b, c) {
    const f = (x) => a * x * x + b * x + c;
    const n = nums.length;
    const out = new Array(n);
    let left = 0, right = n - 1;
    let pos, step;
    if (a >= 0) {
        // A valley or a slope: nothing between the ends is above both, so place the largest result first, from the back.
        pos = n - 1;
        step = -1;
    } else {
        // A hill: nothing between the ends is below both, so place the smallest result first, from the front.
        pos = 0;
        step = 1;
    }
    while (left <= right) {
        const leftValue = f(nums[left]);
        const rightValue = f(nums[right]);
        const takeLeft = a >= 0 ? leftValue >= rightValue : leftValue <= rightValue;
        let value;
        if (takeLeft) {
            value = leftValue;
            left++;
        } else {
            value = rightValue;
            right--;
        }
        out[pos] = value;
        pos += step;
    }
    return out;
}
