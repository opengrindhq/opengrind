/**
 * @param {number} n
 * @param {number[]} primes
 * @return {number}
 */
function nthSuperUglyNumber(n, primes) {
    let count = 0;
    let x = 0;
    while (count < n) {
        x++;
        let rest = x;
        for (const prime of primes) {
            while (rest % prime === 0) rest /= prime;
        }
        if (rest === 1) count++;
    }
    return x;
}
