function countPairsWithWeightedSum(values, x, y, total) {
    const n = values.length;
    let count = 0;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const earlier = values[i];
            const later = values[j];
            const pairSum = earlier * x + later * y;
            if (pairSum === total) count += 1;
        }
    }
    return count;
}
