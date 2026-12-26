/**
 * @param {number[][]} queries
 * @return {number[]}
 */
function countMegaprimes(queries) {
    function isPrime(n) {
        if (n < 2) return false;
        for (let d = 2; d < n; d++) {
            if (n % d === 0) return false;
        }
        return true;
    }

    function allPrimeDigits(n) {
        const digits = String(n);
        for (const c of digits) {
            if (!'2357'.includes(c)) return false;
        }
        return true;
    }

    const answer = [];
    for (const [left, right] of queries) {
        let count = 0;
        for (let n = left; n <= right; n++) {
            if (isPrime(n) && allPrimeDigits(n)) count++;
        }
        answer.push(count);
    }
    return answer;
}
