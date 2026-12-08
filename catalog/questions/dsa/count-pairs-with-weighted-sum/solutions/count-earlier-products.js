function countPairsWithWeightedSum(values, x, y, total) {
    const seen = new Map();
    let count = 0;
    for (const v of values) {
        count += seen.get(total - v * y) || 0;
        const key = v * x;
        seen.set(key, (seen.get(key) || 0) + 1);
    }
    return count;
}
