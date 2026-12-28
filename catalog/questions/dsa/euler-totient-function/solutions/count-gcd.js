function totient(n) {
    let count = 0;
    for (let k = 1; k <= n; k++) {
        const shared = gcd(k, n); // the largest number that divides both
        if (shared === 1) count++;
    }
    return count;
}

function gcd(a, b) {
    while (b !== 0) {
        const rest = a % b;
        a = b;
        b = rest;
    }
    return a;
}
