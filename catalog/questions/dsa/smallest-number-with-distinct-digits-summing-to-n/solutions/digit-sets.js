function smallestNumberWithDigitSum(n) {
    let best = -1;
    for (let mask = 1; mask < 512; mask++) {
        let total = 0, value = 0;
        for (let d = 1; d <= 9; d++) {
            if (mask & (1 << (d - 1))) {
                total += d;
                value = value * 10 + d;
            }
        }
        if (total === n && (best === -1 || value < best)) {
            best = value;
        }
    }
    return best;
}
