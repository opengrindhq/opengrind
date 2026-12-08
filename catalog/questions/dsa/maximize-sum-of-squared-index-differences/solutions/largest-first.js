function maxSquaredIndexSum(x) {
    const sorted = [...x].sort((a, b) => b - a);
    let total = 0;
    for (let i = 0; i < sorted.length; i++) {
        const d = sorted[i] - i;
        total += d * d;
    }
    return total;
}
