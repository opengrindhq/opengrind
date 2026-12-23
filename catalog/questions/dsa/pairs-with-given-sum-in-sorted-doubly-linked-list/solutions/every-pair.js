function pairsWithSum(values, k) {
    const n = values.length;
    const result = [];
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const total = values[i] + values[j];
            if (total === k) {
                result.push([values[i], values[j]]);
            }
        }
    }
    return result;
}
