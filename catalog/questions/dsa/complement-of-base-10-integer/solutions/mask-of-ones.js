function bitwiseComplement(n) {
    // Zero has no bits to flip; its binary form is a single 0, so the complement is 1.
    if (n === 0) return 1;
    let next = 1;
    while (next <= n) next *= 2;  // the smallest power of two above n
    return (next - 1) ^ n;
}
