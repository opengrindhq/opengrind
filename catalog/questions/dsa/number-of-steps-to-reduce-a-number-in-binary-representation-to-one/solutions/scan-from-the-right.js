/**
 * @param {string} s
 * @return {number}
 */
function numSteps(s) {
    let steps = 0;
    let carry = 0;
    for (let i = s.length - 1; i > 0; i--) {
        const total = Number(s[i]) + carry;
        if (total === 0) {
            steps += 1;
        } else if (total === 1) {
            steps += 2;
            carry = 1;
        } else {
            steps += 1;
            carry = 1;
        }
    }
    return steps + carry;
}
