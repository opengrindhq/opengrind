/**
 * @param {number} n
 * @return {number}
 */
function clumsy(n) {
    let total = 0;    // the sum of the terms that are finished
    let current = n;  // the open term, still able to take a multiply or divide
    let sign = 1;     // the sign in front of the open term
    for (let step = 0; step < n - 1; step++) {
        const k = n - 1 - step;  // the next number
        const op = step % 4;     // the operator in front of it
        if (op === 0) {
            current *= k;
        } else if (op === 1) {
            current = Math.floor(current / k);
        } else if (op === 2) {
            // A plus: the open term is finished, and k starts a new one.
            total += sign * current;
            current = k;
            sign = 1;
        } else {
            // A minus: the same, but the new term will be subtracted.
            total += sign * current;
            current = k;
            sign = -1;
        }
    }
    return total + sign * current;
}
