function powerThenDivide(a, b, c, m) {
    if (m === 1) return 0;
    // BigInt keeps products near 10^18 exact.
    const M = BigInt(m);
    // Repeated squaring: A to the power B, keeping only what is left over after whole Ms.
    let power = 1n, base = BigInt(a) % M, n = b;
    while (n > 0) {
        if (n & 1) {
            const product = power * base;
            power = product % M;
        }
        const square = base * base;
        base = square % M;
        n >>= 1;
    }
    // Extended Euclid: each count says how many Cs make that length, when whole Ms are free.
    let longer = M, shorter = BigInt(c) % M;
    let longerCount = 0n, shorterCount = 1n;
    while (shorter !== 0n) {
        const fits = longer / shorter;
        const rest = longer - fits * shorter;
        const restCount = longerCount - fits * shorterCount;
        [longer, longerCount] = [shorter, shorterCount];
        [shorter, shorterCount] = [rest, restCount];
    }
    // The last length above 0 is 1. A negative count becomes positive by adding one M.
    const inverse = (longerCount % M + M) % M;
    const undone = power * inverse;
    const answer = undone % M;
    return Number(answer);
}
