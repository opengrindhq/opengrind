function maxProductDifference(nums) {
    const values = [...nums].sort((a, b) => a - b);
    const n = values.length;
    return values[n - 1] * values[n - 2] - values[0] * values[1];
}
