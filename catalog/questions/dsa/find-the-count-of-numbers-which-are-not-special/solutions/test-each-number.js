function nonSpecialCount(l, r) {
    let special = 0;
    for (let x = l; x <= r; x++) {
        // Count all divisors of x, pairing each small divisor d with its partner x / d.
        let divisors = 0;
        for (let d = 1; d * d <= x; d++) {
            if (x % d === 0) {
                const partner = x / d;
                divisors += d === partner ? 1 : 2;
            }
        }
        // Proper divisors leave out x itself, so x is special when it has exactly three divisors in all.
        if (divisors === 3) {
            special++;
        }
    }
    return (r - l + 1) - special;
}
