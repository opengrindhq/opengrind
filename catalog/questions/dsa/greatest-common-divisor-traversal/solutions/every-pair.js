function canTraverseAllPairs(nums) {
    const gcd = (a, b) => {
        while (b !== 0) [a, b] = [b, a % b];
        return a;
    };
    const n = nums.length;
    const reached = new Array(n).fill(false);
    reached[0] = true;
    const stack = [0];
    while (stack.length > 0) {
        const i = stack.pop();
        for (let j = 0; j < n; j++) {
            if (!reached[j]) {
                const shared = gcd(nums[i], nums[j]);
                if (shared > 1) {
                    reached[j] = true;
                    stack.push(j);
                }
            }
        }
    }
    return reached.every((r) => r);
}
