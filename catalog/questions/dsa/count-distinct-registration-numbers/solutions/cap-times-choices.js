/**
 * @param {number} districts
 * @param {number} letters
 * @param {number[]} digits
 * @return {number}
 */
function countRegistrations(districts, letters, digits) {
    const k = digits.length;
    const codes = Math.min(districts, k * k);
    return codes * letters * letters * k * k * k * k;
}
