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
    let plain = text, repeating = "";
    const open = text.indexOf("(");
    if (open >= 0) {
        plain = text.slice(0, open);
        repeating = text.slice(open + 1, -1);
    }
    let whole = plain, digits = "";
    const dot = plain.indexOf(".");
    if (dot >= 0) {
        whole = plain.slice(0, dot);
        digits = plain.slice(dot + 1);
    }
    const a = digits.length, b = repeating.length;
    // shift copies of the number have the dot right before the block, and head before the dot.
    const shift = 10 ** a;
    const head = Number(whole + digits);
    let num, den;
    if (b === 0) {
        num = head;
        den = shift;
    } else {
        // The block alone is worth block / nines, with one nine for each of its digits.
        const block = Number(repeating);
        const nines = 10 ** b - 1;
        den = shift * nines;
        num = head * nines + block;
    }
    const g = gcd(num, den);
    const lowDen = den / g;
    const lowNum = num / g;
    return [lowNum, lowDen];
}

function gcd(a, b) {
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    return a;
}
