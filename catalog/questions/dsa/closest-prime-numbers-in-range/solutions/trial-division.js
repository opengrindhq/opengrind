/**
 * @param {number} left
 * @param {number} right
 * @return {number[]}
 */
function closestPrimes(left, right) {
    const isPrime = (n) => {
        if (n < 2) {
            return false;
        }
        for (let d = 2; d * d <= n; d++) {
            const remainder = n % d;
            if (remainder === 0) {
                return false;
            }
        }
        return true;
    };

    let best = [-1, -1];
    let bestGap = -1;
    let previous = -1;
    for (let number = left; number <= right; number++) {
        if (!isPrime(number)) {
            continue;
        }
        if (previous !== -1) {
            const gap = number - previous;
            if (bestGap === -1 || gap < bestGap) {
                bestGap = gap;
                best = [previous, number];
            }
        }
        previous = number;
    }
    return best;
}
