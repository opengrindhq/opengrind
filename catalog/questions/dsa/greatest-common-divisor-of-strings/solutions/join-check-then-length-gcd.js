/**
 * @param {string} str1
 * @param {string} str2
 * @return {string}
 */
function gcdOfStrings(str1, str2) {
    if (str1 + str2 !== str2 + str1) {
        return "";
    }
    let a = str1.length, b = str2.length;
    while (b !== 0) {
        const t = a % b;
        a = b;
        b = t;
    }
    return str1.slice(0, a);
}
