function smallestStable(digits, k) {
    const n = digits.length;
    // The answer can't start with 0, so the smallest prefix is a 1 followed by zeros.
    let prefix = 10n ** BigInt(k - 1);
    while (true) {
        const repeated = String(prefix).repeat(Math.floor(n / k) + 1).slice(0, n);
        if (repeated >= digits) return repeated;
        prefix++;
    }
}
