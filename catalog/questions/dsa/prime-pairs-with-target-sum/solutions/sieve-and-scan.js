function findPrimePairs(n) {
    // isPrime[k] stays true until a smaller prime that divides k strikes it out.
    const isPrime = new Array(n + 1).fill(true);
    isPrime[0] = isPrime[1] = false;
    for (let p = 2; p * p <= n; p++) {
        if (isPrime[p]) {
            // A multiple between p and p * p has a smaller prime factor, so it is already gone.
            const square = p * p;
            for (let multiple = square; multiple <= n; multiple += p) isPrime[multiple] = false;
        }
    }

    // Past half of n, the same pairs come back with x and y swapped.
    const pairs = [];
    for (let x = 2; x <= Math.floor(n / 2); x++) {
        const y = n - x;
        if (isPrime[x] && isPrime[y]) pairs.push([x, y]);
    }
    return pairs;
}
