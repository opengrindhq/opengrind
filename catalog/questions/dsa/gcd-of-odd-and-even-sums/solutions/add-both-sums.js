/**
 * @param {number} n
 * @return {number}
 */
function oddEvenGcd(n) {
    let oddSum = 0;
    let evenSum = 0;
    for (let i = 1; i <= n; i++) {
        const odd = 2 * i - 1;
        const even = 2 * i;
        oddSum += odd;
        evenSum += even;
    }

    let a = oddSum;
    let b = evenSum;
    while (b !== 0) {
        const t = a % b;
        a = b;
        b = t;
    }
    return a;
}
