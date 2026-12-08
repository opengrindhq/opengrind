/**
 * @param {string} s
 * @return {number}
 */
function calculate(s) {
    let total = 0, term = 0, number = 0, op = '+';
    for (const ch of s + '+') {
        if (ch === ' ') continue;
        if (ch >= '0' && ch <= '9') {
            number = number * 10 + (ch.charCodeAt(0) - 48);
            continue;
        }
        if (op === '+') {
            total += term;
            term = number;
        } else if (op === '-') {
            total += term;
            term = -number;
        } else if (op === '*') {
            term *= number;
        } else {
            term = Math.trunc(term / number);
        }
        op = ch;
        number = 0;
    }
    return total + term;
}
