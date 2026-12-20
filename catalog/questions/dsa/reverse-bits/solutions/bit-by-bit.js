function reverseBits(n) {
    let result = 0;
    for (let i = 0; i < 32; i++) {
        const low = n & 1;  // the lowest bit of what is left of n
        result = ((result << 1) | low) >>> 0;
        n >>>= 1;
    }
    return result;
}
