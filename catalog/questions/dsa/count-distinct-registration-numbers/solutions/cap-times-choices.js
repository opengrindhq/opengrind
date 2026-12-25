/**
 * @param {number} districts
 * @param {number} letters
 * @param {number[]} digits
 * @return {number}
 */
function countRegistrations(districts, letters, digits) {
    const k = digits.length;
    // What one district can issue, whatever its code is.
    const series = letters * letters;
    let numbers = 1;
    for (let place = 0; place < 4; place++) {
        numbers *= k;
    }
    const share = series * numbers;
    // Only k * k two-digit codes exist, and no two districts share one.
    const pool = k * k;
    const codes = Math.min(districts, pool);
    const total = codes * share;
    return total;
}
