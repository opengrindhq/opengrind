function countPrimeSetBits(left, right) {
    // Bit k is set when k is a prime number. Every number here has at most 19 set bits.
    const primeBits = (1 << 2) | (1 << 3) | (1 << 5) | (1 << 7) | (1 << 11) | (1 << 13) | (1 << 17) | (1 << 19);
    let count = 0;
    for (let x = left; x <= right; x++) {
        let bits = 0;
        for (let v = x; v > 0; v >>= 1) {
            bits += v & 1;
        }
        if ((primeBits >> bits) & 1) count++;
    }
    return count;
}
