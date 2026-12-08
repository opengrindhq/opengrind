function topDigit(x) {
    let best = 0;
    while (x > 0) {
        best = Math.max(best, x % 10);
        x = Math.floor(x / 10);
    }
    return best;
}

function concatenateLargestDigits(a, b, c) {
    return topDigit(a) * 100 + topDigit(b) * 10 + topDigit(c);
}
