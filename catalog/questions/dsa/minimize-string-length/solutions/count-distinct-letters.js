/**
 * @param {string} s
 * @return {number}
 */
function minimizedStringLength(s) {
    return new Set(s).size;
}
