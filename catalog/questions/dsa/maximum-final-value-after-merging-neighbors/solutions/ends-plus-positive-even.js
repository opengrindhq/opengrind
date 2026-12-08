function maxFinal(values) {
    const n = values.length;
    let total = values[0] + values[n - 1];
    for (let i = 2; i < n - 2; i += 2) {
        total += Math.max(0, values[i]);
    }
    return total;
}
