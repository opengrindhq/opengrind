/**
 * @param {string} num1
 * @param {string} num2
 * @return {string}
 */
function complexNumberMultiply(num1, num2) {
    const [a, b] = parts(num1);
    const [c, d] = parts(num2);
    const ac = a * c;
    const ad = a * d;
    const bc = b * c;
    const bd = b * d; // carries i * i, which is -1
    const realSum = ac - bd;
    const imagSum = ad + bc;
    return `${realSum}+${imagSum}i`;
}

function parts(text) {
    const plus = text.indexOf('+');
    const realText = text.slice(0, plus);
    const real = Number(realText);
    const imagText = text.slice(plus + 1, -1);
    const imag = Number(imagText);
    return [real, imag];
}
