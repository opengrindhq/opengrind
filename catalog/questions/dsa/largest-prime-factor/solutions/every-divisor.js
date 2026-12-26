function isPrime(d) {
    if (d < 2) return false;
    for (let k = 2; k * k <= d; k++) {
        if (d % k === 0) return false;
    }
    return true;
}

/**
 * @param {number} n
 * @return {number}
 */
function largestPrimeFactor(n) {
    for (let d = n; d > 1; d--) {
        if (n % d === 0 && isPrime(d)) return d;
    }
    return -1;
}
