function isStrictlyPalindromic(n) {
    for (let base = 2; base < n - 1; base++) {
        // The remainders are the digits of n in this base, last digit first.
        const digits = [];
        let m = n;
        while (m > 0) {
            const digit = m % base;
            digits.push(digit);
            m = Math.floor(m / base);
        }
        const written = [...digits].reverse();
        if (digits.some((digit, i) => digit !== written[i])) return false;
    }
    return true;
}
