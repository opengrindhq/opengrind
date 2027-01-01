/**
 * @param {number} a
 * @param {number} b
 * @param {number} c
 * @return {number}
 */
function commonDigit(a, b, c) {
    let shared = new Set([0, 1, 2, 3, 4, 5, 6, 7, 8, 9]); // before reading anything, any digit could be the one
    for (const number of [a, b, c]) {
        const digits = new Set(Array.from(String(number), Number));
        shared = new Set([...shared].filter((digit) => digits.has(digit))); // drop every digit this number lacks
    }
    if (shared.size === 0) return -1;
    return [...shared][0];
}
