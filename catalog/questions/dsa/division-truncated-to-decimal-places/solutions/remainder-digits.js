function divideTruncated(x, y, n) {
    const a = Math.abs(x), b = Math.abs(y);
    const whole = Math.floor(a / b), first = a % b;
    let rem = first;
    let digits = "";
    for (let i = 0; i < n; i++) {
        const tens = rem * 10;
        const digit = Math.floor(tens / b);
        const used = digit * b;
        rem = tens - used;
        digits += digit;
    }
    const isZero = whole === 0 && /^0*$/.test(digits);
    const sign = (x < 0) !== (y < 0) && !isZero ? "-" : "";
    return sign + whole + "." + digits;
}
