function isPrime(n) {
    if (n < 2) return false;
    for (let i = 2; i * i <= n; i++) {
        if (n % i === 0) return false;
    }
    return true;
}

function sumLargestPrimes(s) {
    const found = new Set();
    const n = s.length;
    for (let i = 0; i < n; i++) {
        let value = 0;
        for (let j = i; j < n; j++) {
            value = value * 10 + (s.charCodeAt(j) - 48);
            if (!found.has(value) && isPrime(value)) found.add(value);
        }
    }
    const top = [...found].sort((a, b) => b - a).slice(0, 3);
    return top.reduce((acc, v) => acc + v, 0);
}
