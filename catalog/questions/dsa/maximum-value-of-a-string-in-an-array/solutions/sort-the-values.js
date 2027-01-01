/**
 * @param {string[]} strs
 * @return {number}
 */
function maximumValue(strs) {
    const values = [];
    for (const s of strs) {
        const digitsOnly = /^[0-9]+$/.test(s);
        const value = digitsOnly ? parseInt(s, 10) : s.length;
        values.push(value);
    }
    values.sort((a, b) => a - b);
    return values[values.length - 1];
}
