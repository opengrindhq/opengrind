function maxEqualSum(stack1, stack2, stack3) {
    const stacks = [stack1, stack2, stack3];
    const sums = stacks.map(s => s.reduce((a, b) => a + b, 0));
    const tops = stacks.map(s => s.length - 1);
    let largest = Math.max(...sums), limit = Math.min(...sums);
    while (largest > limit) {
        // No shared sum can be above the smallest sum, so the largest stack has to come down.
        const k = sums.indexOf(largest);
        const item = stacks[k][tops[k]];
        sums[k] -= item;
        tops[k]--;
        largest = Math.max(...sums);
        limit = Math.min(...sums);
    }
    return limit;
}
