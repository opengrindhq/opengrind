function countSetBits(n) {
    let total = 0;
    const rows = n + 1; // the numbers 0 to n; 0 adds no ones
    for (let b = 0; 2 ** b <= n; b++) {
        const p = 2 ** b;
        const period = p * 2; // p zeros, then p ones
        const whole = Math.floor(rows / period);
        const leftover = rows % period;
        const extra = Math.max(0, leftover - p); // the leftover rows start with p zeros
        const ones = whole * p + extra;
        total += ones;
    }
    return total % 1000000007;
}
