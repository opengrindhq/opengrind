/**
 * @param {number[][]} queries
 * @return {number[]}
 */
function countMegaprimes(queries) {
    const limit = 8000;
    const isPrime = new Array(limit + 1).fill(true);
    isPrime[0] = false;
    isPrime[1] = false;
    for (let p = 2; p * p <= limit; p++) {
        if (isPrime[p]) {
            for (let m = p * p; m <= limit; m += p) isPrime[m] = false;
        }
    }
    const prefix = new Array(limit + 1).fill(0);
    for (let n = 1; n <= limit; n++) {
        let good = isPrime[n];
        for (let x = n; x > 0 && good; x = Math.floor(x / 10)) {
            const d = x % 10;
            if (d !== 2 && d !== 3 && d !== 5 && d !== 7) good = false;
        }
        prefix[n] = prefix[n - 1] + (good ? 1 : 0);
    }
    return queries.map((q) => prefix[q[1]] - prefix[q[0] - 1]);
}
