function swapBitPairs(n) {
    const evens = n & 0xAAAAAAAA;  // the bits at even positions, the rest 0
    const down = evens >>> 1;
    const odds = n & 0x55555555;  // the bits at odd positions, the rest 0
    const up = odds << 1;
    return down | up;
}
