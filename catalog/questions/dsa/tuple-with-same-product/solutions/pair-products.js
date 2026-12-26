function tupleSameProduct(nums) {
    const ways = new Map(); // product -> how many pairs multiply to it
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const product = nums[i] * nums[j];
            ways.set(product, (ways.get(product) || 0) + 1);
        }
    }
    let total = 0;
    for (const k of ways.values()) {
        const added = 4 * k * (k - 1); // k first pairs, k - 1 second pairs, two orders inside each
        total += added;
    }
    return total;
}
