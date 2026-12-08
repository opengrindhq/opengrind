function isFibonacci(n) {
    return isSquare(5 * n * n + 4) || isSquare(5 * n * n - 4);
}

function isSquare(x) {
    if (x < 0) return false;
    let r = Math.floor(Math.sqrt(x));
    while (r * r > x) r--;
    while ((r + 1) * (r + 1) <= x) r++;
    return r * r === x;
}
