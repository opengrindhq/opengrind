/**
 * @param {number} n
 * @return {number}
 */
function oddEvenGcd(n) {
    let a = n * n;
    let b = n * (n + 1);
    while (b !== 0) {
        const t = a % b;
        a = b;
        b = t;
    }
    return a;
}
