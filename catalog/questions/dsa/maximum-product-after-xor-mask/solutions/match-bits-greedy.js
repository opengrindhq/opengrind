function maximumXorProduct(a, b, n) {
    // Numbers up to 2^50 times each other pass 2^53, so the arithmetic is done in BigInt.
    const mod = 1000000007n;
    const first = BigInt(a);
    const second = BigInt(b);
    const shift = BigInt(n);
    let mask = 0n;
    // Bits at or above n can't change, so they already set how far apart the two results start.
    let gap = ((first >> shift) << shift) - ((second >> shift) << shift);
    for (let i = n - 1; i >= 0; i--) {
        const bit = 1n << BigInt(i);
        const bitA = (first & bit) !== 0n ? 1n : 0n;
        const bitB = (second & bit) !== 0n ? 1n : 0n;
        if (bitA === bitB) {
            if (bitA === 0n) mask |= bit;
        } else if (gap > 0n) {
            if (bitB === 0n) mask |= bit;
            gap -= bit;
        } else {
            if (bitA === 0n) mask |= bit;
            gap += bit;
        }
    }
    const resultA = (first ^ mask) % mod;
    const resultB = (second ^ mask) % mod;
    return Number(resultA * resultB % mod);
}
