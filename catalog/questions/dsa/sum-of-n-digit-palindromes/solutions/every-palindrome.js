/**
 * @param {number} n
 * @return {string}
 */
function sumPalindromes(n) {
    const halfLength = Math.floor((n + 1) / 2);
    const first = n === 1 ? 0 : 10 ** (halfLength - 1);
    const last = 10 ** halfLength - 1;
    let total = 0n;
    for (let half = first; half <= last; half++) {
        const left = String(half);
        // An odd length has one middle digit, already in left.
        const right = left.split("").reverse().join("").slice(n % 2);
        const number = BigInt(left + right);
        total += number;
    }
    return total.toString();
}
