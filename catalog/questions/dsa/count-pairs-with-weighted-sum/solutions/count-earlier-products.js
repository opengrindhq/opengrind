function countPairsWithWeightedSum(values, x, y, total) {
    const seen = new Map();
    let count = 0;
    for (const value of values) {
        const needed = total - value * y;
        const matches = seen.get(needed) || 0;
        count += matches;
        const product = value * x;
        seen.set(product, (seen.get(product) || 0) + 1);
    }
    return count;
}
