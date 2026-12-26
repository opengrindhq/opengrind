function sortTransformedArray(nums, a, b, c) {
    // Not the optimal answer: the results are sorted from scratch, though the input is already in order.
    const results = [];
    for (const x of nums) {
        const value = a * x * x + b * x + c;
        results.push(value);
    }
    const out = [...results].sort((p, q) => p - q);
    return out;
}
