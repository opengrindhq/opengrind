/**
 * @param {number} n
 * @param {number[]} primes
 * @return {number}
 */
function nthSuperUglyNumber(n, primes) {
    const ugly = [1];
    const pointer = new Array(primes.length).fill(0);
    const offer = [...primes];
    while (ugly.length < n) {
        let value = offer[0];
        for (const product of offer) value = Math.min(value, product);
        ugly.push(value);
        // Several primes can offer the same value; each of them moves on, so the value is listed once.
        for (let j = 0; j < primes.length; j++) {
            if (offer[j] === value) {
                pointer[j]++;
                offer[j] = ugly[pointer[j]] * primes[j];
            }
        }
    }
    return ugly[n - 1];
}
