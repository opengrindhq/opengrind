function isPrime(value) {
    if (value < 2) return false;
    for (let d = 2; d * d <= value; d++) {
        if (value % d === 0) return false;
    }
    return true;
}

function sumLargestPrimes(s) {
    const found = new Set();
    const n = s.length;
    for (let start = 0; start < n; start++) {
        let value = 0;
        for (let end = start; end < n; end++) {
            const digit = s.charCodeAt(end) - 48;
            value = value * 10 + digit;
            if (!found.has(value) && isPrime(value)) found.add(value);
        }
    }
    const top = [...found].sort((a, b) => b - a).slice(0, 3);
    return top.reduce((total, prime) => total + prime, 0);
}
