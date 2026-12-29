function minOperations(nums) {
    let limit = 1;
    for (const x of nums) limit = Math.max(limit, x);
    // Each number's smallest prime factor: the first divisor from 2 up that works.
    const factors = [];
    for (let j = 0; j < nums.length; j++) {
        const value = nums[j];
        let d = 2;
        while (d * d <= value && value % d !== 0) d++;
        // No divisor up to the square root means value is prime (or 1).
        const factor = d * d <= value ? d : value;
        factors.push(factor);
    }
    let ops = 0;
    for (let i = nums.length - 1; i >= 0; i--) {
        const x = nums[i];
        const small = factors[i];
        if (x <= limit) {
            limit = x;
        } else if (small <= limit) {
            ops++;
            limit = small;
        } else {
            return -1;
        }
    }
    return ops;
}
