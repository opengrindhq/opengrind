/**
 * @param {number} a
 * @param {number} b
 * @param {number} c
 * @return {number}
 */
function commonDigit(a, b, c) {
    let kept = new Set([0, 1, 2, 3, 4, 5, 6, 7, 8, 9]); // before reading anything, any digit could be the one
    for (const number of [a, b, c]) {
        const digits = new Set(Array.from(String(number), Number));
        kept = new Set([...kept].filter((digit) => digits.has(digit))); // drop every digit this number lacks
    }
    const answer = kept.size > 0 ? [...kept][0] : -1; // the one digit left, or -1 if none is
    return answer;
}
