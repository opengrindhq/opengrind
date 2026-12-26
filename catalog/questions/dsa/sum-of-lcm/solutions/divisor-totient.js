// How many numbers from 1 to m share no factor above 1 with m.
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

// The group sum of m: the numbers from 1 to m that share no factor above 1 with m, added up.
function coprimeSum(m) {
    if (m === 1) return 1;
    return m * totient(m) / 2;
}

function sumOfLcm(n) {
    let total = 0;
    for (let d = 1; d * d <= n; d++) {
        const remainder = n % d;
        if (remainder === 0) {
            // d divides n, and so does its partner n / d. Add the group sum of each.
            const other = n / d;
            const dSum = coprimeSum(d);
            total += dSum;
            if (d * d !== n) {
                const otherSum = coprimeSum(other);
                total += otherSum;
            }
        }
    }
    return total * n;
}
