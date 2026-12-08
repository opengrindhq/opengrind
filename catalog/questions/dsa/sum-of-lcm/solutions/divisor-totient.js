function totient(m) {
    let result = m;
    for (let p = 2; p * p <= m; p++) {
        if (m % p === 0) {
            while (m % p === 0) m /= p;
            result -= result / p;
        }
    }
    if (m > 1) result -= result / m;
    return result;
}

function coprimeSum(m) {
    if (m === 1) return 1;
    return m * totient(m) / 2;
}

function sumOfLcm(n) {
    let total = 0;
    for (let d = 1; d * d <= n; d++) {
        if (n % d === 0) {
            total += coprimeSum(d);
            if (d * d !== n) total += coprimeSum(n / d);
        }
    }
    return total * n;
}
