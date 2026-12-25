/**
 * @param {number} start
 * @param {number} finish
 * @param {number} limit
 * @param {string} s
 * @return {number}
 */
function numberOfPowerfulInt(start, finish, limit, s) {
    let count = 0;
    for (let x = start; x <= finish; x++) {
        const text = String(x);
        const powerful = text.endsWith(s) && [...text].every((ch) => ch <= String(limit));
        if (powerful) count += 1;
    }
    return count;
}
