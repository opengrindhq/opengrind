function gcd(a, b) {
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    return a;
}

function sumOfLcm(n) {
    let total = 0;
    for (let i = 1; i <= n; i++) {
        const g = gcd(i, n);
        const rest = n / g;
        const multiple = i * rest;
        total += multiple;
    }
    return total;
}
