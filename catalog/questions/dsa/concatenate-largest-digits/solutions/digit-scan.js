function topDigit(x) {
    let best = 0;
    while (x > 0) {
        const digit = x % 10;
        best = Math.max(best, digit);
        x = Math.floor(x / 10);
    }
    return best;
}

function concatenateLargestDigits(a, b, c) {
    const first = topDigit(a);
    const second = topDigit(b);
    const third = topDigit(c);
    return first * 100 + second * 10 + third;
}
