function smallestNumberWithDigitProduct(n) {
    if (n === 1) return 1;
    const digits = [];
    for (let d = 9; d >= 2; d--) {
        while (n % d === 0) {
            digits.push(d);
            n /= d;
        }
    }
    if (n !== 1) return 0;
    digits.sort((a, b) => a - b);
    let value = 0;
    for (const digit of digits) {
        value = value * 10 + digit;
        if (value > 2147483647) return 0;
    }
    return value;
}
