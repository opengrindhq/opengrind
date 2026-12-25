function consecutiveNumbersSum(n) {
    // Take every 2 out; the 2s do not change the count.
    while (n % 2 === 0) n /= 2;
    // Count the divisors of what is left, using each prime's exponent.
    let count = 1;
    for (let p = 3; p * p <= n; p += 2) {
        let exponent = 0;
        while (n % p === 0) {
            n /= p;
            exponent++;
        }
        count *= exponent + 1;
    }
    if (n > 1) count *= 2;
    return count;
}
