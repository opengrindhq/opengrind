function smallestPrefixWithKPrimes(queries) {
    let limit = 1;
    for (const q of queries) limit = Math.max(limit, q[1]);
    const isPrime = new Uint8Array(limit + 1).fill(1);
    isPrime[0] = isPrime[1] = 0;
    for (let i = 2; i * i <= limit; i++) {
        if (isPrime[i]) {
            const square = i * i; // smaller multiples of i are already struck out
            for (let j = square; j <= limit; j += i) isPrime[j] = 0;
        }
    }
    const count = new Int32Array(limit + 1); // count[x] = primes from 1 to x
    for (let x = 1; x <= limit; x++) count[x] = count[x - 1] + isPrime[x];
    const answers = [];
    for (const [a, b, k] of queries) {
        const before = count[a - 1]; // primes too small for this query
        const target = before + k;
        const reach = count[b];
        if (reach < target) {
            answers.push(-1);
            continue;
        }
        let lo = 0, hi = count.length;
        while (lo < hi) { // find the first x with count[x] >= target
            const mid = (lo + hi) >> 1;
            const midCount = count[mid];
            if (midCount < target) lo = mid + 1;
            else hi = mid;
        }
        answers.push(lo);
    }
    return answers;
}
