function sumOfMultiples(n) {
    // The multiples of k up to n are k, 2k, ... mk, where m is n / k. Their sum is k * (1 + ... + m).
    const part = (k) => {
        const m = Math.floor(n / k);
        return k * m * (m + 1) / 2;
    };
    const singles = part(3) + part(5) + part(7);
    const pairs = part(15) + part(21) + part(35);  // numbers that two of the divisors share
    const triple = part(105);  // numbers that all three share
    return singles - pairs + triple;
}
