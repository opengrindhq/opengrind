function sumGcd(n) {
    let total = 0;
    for (let i = 1; i <= n; i++) {
        for (let j = i + 1; j <= n; j++) {
            const g = gcd(i, j);
            total += g;
        }
    }
    return total;
}

function gcd(a, b) {
    while (b !== 0) {
        const rest = a % b;
        a = b;
        b = rest;
    }
    return a;
}
