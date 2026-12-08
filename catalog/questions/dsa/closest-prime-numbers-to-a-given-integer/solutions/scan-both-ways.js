function isPrime(x) {
    if (x < 2) return false;
    for (let i = 2; i * i <= x; i++) {
        if (x % i === 0) return false;
    }
    return true;
}

/**
 * @param {number} n
 * @return {number[]}
 */
function closestPrimes(n) {
    if (isPrime(n)) return [n];
    let low = n - 1;
    while (low >= 2 && !isPrime(low)) low--;
    let high = n + 1;
    while (!isPrime(high)) high++;
    if (low < 2) return [high];
    const down = n - low, up = high - n;
    if (down < up) return [low];
    if (up < down) return [high];
    return [low, high];
}
