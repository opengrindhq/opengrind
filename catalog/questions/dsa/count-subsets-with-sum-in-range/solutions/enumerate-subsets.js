function countSubsets(values, low, high) {
    const n = values.length;
    let count = 0;
    for (let mask = 0; mask < (1 << n); mask++) {
        let total = 0;
        for (let i = 0; i < n; i++) {
            if (mask >> i & 1) total += values[i];
        }
        if (low <= total && total <= high) count++;
    }
    return count;
}
