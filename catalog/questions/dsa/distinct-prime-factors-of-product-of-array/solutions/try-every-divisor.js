/**
 * @param {number[]} nums
 * @return {number}
 */
function distinctPrimeFactors(nums) {
    const primes = new Set();
    for (const value of nums) {
        let left = value;
        const pieces = [];
        let divisor = 2;
        while (left > 1) {
            if (left % divisor === 0) {
                pieces.push(divisor);
                left /= divisor;
            } else {
                divisor++;
            }
        }
        for (const piece of pieces) primes.add(piece);
    }
    return primes.size;
}
