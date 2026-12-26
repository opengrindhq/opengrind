function countPrimeSetBits(left, right) {
    // Bit k of primeBits is 1 when k is prime. Every number here has at most 19 ones.
    const primeBits = (1 << 2) | (1 << 3) | (1 << 5) | (1 << 7) | (1 << 11) | (1 << 13) | (1 << 17) | (1 << 19);
    let count = 0;
    for (let x = left; x <= right; x++) {
        let ones = 0;
        for (let v = x; v > 0; v >>= 1) {
            ones += v & 1;
        }
        if ((primeBits >> ones) & 1) count++;
    }
    return count;
}
