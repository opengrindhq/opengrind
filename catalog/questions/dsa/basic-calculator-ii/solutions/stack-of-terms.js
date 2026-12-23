/**
 * @param {string} s
 * @return {number}
 */
function calculate(s) {
    const terms = [];
    let number = 0, op = '+';
    for (const ch of s + '+') {
        if (ch === ' ') continue;
        if (ch >= '0' && ch <= '9') {
            number = number * 10 + (ch.charCodeAt(0) - 48);
            continue;
        }
        if (op === '+') {
            terms.push(number);
        } else if (op === '-') {
            terms.push(-number);
        } else if (op === '*') {
            terms.push(terms.pop() * number);
        } else {
            terms.push(Math.trunc(terms.pop() / number));
        }
        op = ch;
        number = 0;
    }
    return terms.reduce((total, term) => total + term, 0);
}
