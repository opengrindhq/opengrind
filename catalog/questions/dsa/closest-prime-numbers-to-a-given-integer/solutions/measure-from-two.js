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
    let closest = [];
    let best = n + 1; // farther from n than 2 can be
    let x = 2;
    while (x - n <= best) { // past n, a number farther than the best can't win
        const gap = Math.abs(x - n);
        const prime = isPrime(x);
        if (prime && gap < best) {
            closest = [x];
            best = gap;
        } else if (prime) {
            closest.push(x);
        }
        x++;
    }
    return closest;
}
