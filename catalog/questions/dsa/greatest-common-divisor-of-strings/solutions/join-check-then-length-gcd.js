/**
 * @param {string} str1
 * @param {string} str2
 * @return {string}
 */
function gcdOfStrings(str1, str2) {
    const forward = str1 + str2;
    const backward = str2 + str1;
    if (forward !== backward) {
        return "";
    }
    let a = str1.length, b = str2.length;
    while (b !== 0) {
        const left = a % b;
        a = b;
        b = left;
    }
    return str1.slice(0, a);
}
