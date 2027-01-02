function kthDigit(n, m, k) {
    let power = 1n;
    for (let i = 0; i < m; i++) power *= BigInt(n);
    let unit = 1n;
    for (let i = 1; i < k; i++) unit *= 10n;
    const kept = power / unit;
    const digit = kept % 10n;
    return Number(digit);
}
