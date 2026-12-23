/**
 * @param {string} s
 * @return {number}
 */
function minAddToMakeValid(s) {
    // Each "()" pair needs no insertion, so drop pairs until none are left.
    while (s.includes("()")) {
        s = s.replaceAll("()", "");
    }
    return s.length;
}
