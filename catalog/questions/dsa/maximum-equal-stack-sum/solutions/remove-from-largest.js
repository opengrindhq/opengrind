function maxEqualSum(stack1, stack2, stack3) {
    const stacks = [stack1, stack2, stack3];
    const sums = stacks.map(s => s.reduce((a, b) => a + b, 0));
    const tops = stacks.map(s => s.length - 1);
    while (sums[0] !== sums[1] || sums[1] !== sums[2]) {
        let k = 0;
        for (let i = 1; i < 3; i++) if (sums[i] > sums[k]) k = i;
        sums[k] -= stacks[k][tops[k]];
        tops[k]--;
    }
    return sums[0];
}
