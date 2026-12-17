/**
 * @param {string} s
 * @return {boolean}
 */
function isValid(s) {
    let previous = null;
    while (previous !== s) {
        previous = s;
        s = s.replaceAll("()", "").replaceAll("[]", "").replaceAll("{}", "");
    }
    return s === "";
}
