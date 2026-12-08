/**
 * @param {string} s
 * @param {string} t
 * @return {boolean}
 */
function isRationalEqual(s, t) {
    const [sNum, sDen] = toFraction(s);
    const [tNum, tDen] = toFraction(t);
    return sNum === tNum && sDen === tDen;
}

function toFraction(text) {
    let head = text, repeating = "";
    const open = text.indexOf("(");
    if (open >= 0) {
        head = text.slice(0, open);
        repeating = text.slice(open + 1, -1);
    }
    let whole = head, digits = "";
    const dot = head.indexOf(".");
    if (dot >= 0) {
        whole = head.slice(0, dot);
        digits = head.slice(dot + 1);
    }
    const a = digits.length, b = repeating.length;
    const headValue = Number(whole + digits);
    let num, den;
    if (b === 0) {
        num = headValue;
        den = 10 ** a;
    } else {
        const nines = 10 ** b - 1;
        den = 10 ** a * nines;
        num = headValue * nines + Number(repeating);
    }
    const g = gcd(num, den);
    return [num / g, den / g];
}

function gcd(a, b) {
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    return a;
}
