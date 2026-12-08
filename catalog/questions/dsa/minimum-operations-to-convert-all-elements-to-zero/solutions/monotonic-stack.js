function minOperations(nums) {
    const stack = [];
    let ops = 0;
    for (const x of nums) {
        while (stack.length && stack[stack.length - 1] > x) stack.pop();
        if (x === 0) continue;
        if (!stack.length || stack[stack.length - 1] < x) {
            ops++;
            stack.push(x);
        }
    }
    return ops;
}
