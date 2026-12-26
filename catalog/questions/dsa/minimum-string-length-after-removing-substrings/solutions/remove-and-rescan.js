/**
 * @param {string} s
 * @return {number}
 */
function minLength(s) {
    while (true) {
        if (s.includes("AB")) {
            s = s.replace("AB", "");
        } else if (s.includes("CD")) {
            s = s.replace("CD", "");
        } else {
            return s.length;
        }
    }
}
