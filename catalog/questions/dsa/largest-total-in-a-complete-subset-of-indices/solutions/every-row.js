function maximumSum(nums) {
    const n = nums.length;
    // Every square a product of two positions could be.
    const squares = new Set();
    for (let r = 1; r <= n; r++) squares.add(r * r);
    let best = 0;
    const products = new Array(n).fill(0);
    for (let i = 1; i <= n; i++) {
        // products[j - 1] is i * j, for every position j.
        for (let j = 1; j <= n; j++) products[j - 1] = i * j;
        let total = 0;
        for (let j = 1; j <= n; j++) {
            if (squares.has(products[j - 1])) total += nums[j - 1];
        }
        best = Math.max(best, total);
    }
    return best;
}
