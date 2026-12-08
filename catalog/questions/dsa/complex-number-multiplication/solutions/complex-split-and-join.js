/**
 * @param {string} num1
 * @param {string} num2
 * @return {string}
 */
function complexNumberMultiply(num1, num2) {
    const [a, b] = parse(num1);
    const [c, d] = parse(num2);
    return `${a * c - b * d}+${a * d + b * c}i`;
}

function parse(text) {
    const plus = text.indexOf('+');
    return [Number(text.slice(0, plus)), Number(text.slice(plus + 1, -1))];
}
