function divideTruncated(x, y, n) {
    const a = BigInt(Math.abs(x)), b = BigInt(Math.abs(y));
    const whole = a / b;
    let scaled = a;
    let digits = "";
    for (let i = 0; i < n; i++) {
        scaled *= 10n;
        const fits = scaled / b;
        const digit = fits % 10n;
        digits += digit;
    }
    const isZero = whole === 0n && /^0*$/.test(digits);
    const sign = (x < 0) !== (y < 0) && !isZero ? "-" : "";
    return sign + whole + "." + digits;
}
