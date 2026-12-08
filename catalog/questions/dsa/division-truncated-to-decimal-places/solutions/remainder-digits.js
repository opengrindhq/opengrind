function divideTruncated(x, y, n) {
    const a = Math.abs(x), b = Math.abs(y);
    const whole = Math.floor(a / b);
    let rem = a % b;
    let digits = "";
    for (let i = 0; i < n; i++) {
        rem *= 10;
        digits += Math.floor(rem / b);
        rem %= b;
    }
    const isZero = whole === 0 && /^0*$/.test(digits);
    const sign = (x < 0) !== (y < 0) && !isZero ? "-" : "";
    return sign + whole + "." + digits;
}
