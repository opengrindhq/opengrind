/**
 * @param {number} n
 * @return {number}
 */
function numPrimeArrangements(n) {
    const MOD = 1000000007;
    const order = Array.from({ length: n }, (_, i) => i + 1);
    let count = 0;
    do {
        let fits = true;
        for (let position = 1; position <= n; position++) {
            const number = order[position - 1];
            if (isPrime(number) && !isPrime(position)) {  // one misplaced prime is enough
                fits = false;
                break;
            }
        }
        if (fits) count++;
    } while (nextOrder(order));
    return count % MOD;
}

function isPrime(x) {
    if (x < 2) return false;
    for (let d = 2; d * d <= x; d++) {
        if (x % d === 0) return false;
    }
    return true;
}

// Turns order into the next ordering, smallest first. Returns false after the last one.
function nextOrder(order) {
    let i = order.length - 2;
    while (i >= 0 && order[i] > order[i + 1]) i--;
    if (i < 0) return false;
    let j = order.length - 1;
    while (order[j] < order[i]) j--;
    [order[i], order[j]] = [order[j], order[i]];
    for (let a = i + 1, b = order.length - 1; a < b; a++, b--) {
        [order[a], order[b]] = [order[b], order[a]];
    }
    return true;
}
