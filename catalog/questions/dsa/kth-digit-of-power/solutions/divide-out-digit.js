function kthDigit(n, m, k) {
    const p = BigInt(n) ** BigInt(m);
    const unit = 10n ** BigInt(k - 1);
    return Number((p / unit) % 10n);
}
