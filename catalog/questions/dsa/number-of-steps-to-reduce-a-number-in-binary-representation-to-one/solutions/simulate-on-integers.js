/**
 * @param {string} s
 * @return {number}
 */
function numSteps(s) {
    let x = BigInt("0b" + s);
    let steps = 0;
    while (x !== 1n) {
        if (x % 2n === 0n) {
            x /= 2n;
        } else {
            x += 1n;
        }
        steps += 1;
    }
    return steps;
}
