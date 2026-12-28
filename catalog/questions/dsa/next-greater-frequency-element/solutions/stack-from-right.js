function nextGreaterFrequency(nums) {
    const freq = new Map();
    for (const x of nums) freq.set(x, (freq.get(x) || 0) + 1);
    const counts = nums.map((x) => freq.get(x)); // how often the value at each position appears
    const n = nums.length;
    const result = new Array(n).fill(-1);
    const stack = []; // positions that can still be an answer, the nearest on top
    for (let i = n - 1; i >= 0; i--) {
        while (stack.length && counts[stack[stack.length - 1]] <= counts[i]) {
            stack.pop(); // position i is nearer to everyone on the left, and at least as high
        }
        if (stack.length) {
            const j = stack[stack.length - 1];
            result[i] = nums[j];
        }
        stack.push(i);
    }
    return result;
}
