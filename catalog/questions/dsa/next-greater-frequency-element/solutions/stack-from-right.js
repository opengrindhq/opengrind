function nextGreaterFrequency(nums) {
    const freq = new Map();
    for (const x of nums) freq.set(x, (freq.get(x) || 0) + 1);
    const n = nums.length;
    const result = new Array(n).fill(-1);
    const stack = [];
    for (let i = n - 1; i >= 0; i--) {
        const count = freq.get(nums[i]);
        while (stack.length && freq.get(nums[stack[stack.length - 1]]) <= count) stack.pop();
        if (stack.length) result[i] = nums[stack[stack.length - 1]];
        stack.push(i);
    }
    return result;
}
