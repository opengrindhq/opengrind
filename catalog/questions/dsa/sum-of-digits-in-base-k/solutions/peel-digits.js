function sumBase(n, k) {
    let total = 0;
    while (n > 0) {
        const digit = n % k;
        total += digit;
        n = Math.floor(n / k);
    }
    return total;
}
