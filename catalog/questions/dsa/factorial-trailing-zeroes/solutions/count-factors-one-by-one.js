/**
 * @param {number} n
 * @return {number}
 */
function trailingZeroes(n) {
    let total = 0;
    for (let number = 1; number <= n; number++) {
        let rest = number;
        while (rest % 5 === 0) {  // a number like 25 holds more than one 5
            total++;
            rest /= 5;
        }
    }
    return total;
}
