function countDigits(x) {
    let n = BigInt(x);
    let count = 0;
    while (n > 0n) {
        n /= 10n;
        count++;
    }
    return count;
}
