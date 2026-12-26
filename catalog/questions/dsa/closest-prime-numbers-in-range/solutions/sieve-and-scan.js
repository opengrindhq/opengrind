/**
 * @param {number} left
 * @param {number} right
 * @return {number[]}
 */
function closestPrimes(left, right) {
    // isPrime[k] stays true until a smaller prime that divides k strikes it out.
    const isPrime = new Array(right + 1).fill(true);
    isPrime[0] = false;
    isPrime[1] = false;
    for (let p = 2; p * p <= right; p++) {
        if (isPrime[p]) {
            const square = p * p;
            for (let multiple = square; multiple <= right; multiple += p) {
                isPrime[multiple] = false;
            }
        }
    }
    // Only neighbouring primes can be closest. A strictly smaller gap replaces the best pair,
    // which keeps the first pair with that gap.
    let best = [-1, -1];
    let bestGap = -1;
    let previous = -1;
    for (let number = left; number <= right; number++) {
        if (!isPrime[number]) {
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
