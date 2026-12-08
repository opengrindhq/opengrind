/**
 * @param {string} s
 * @return {boolean}
 */
function checkOnesSegment(s) {
    let seenZero = false;
    for (const c of s) {
        if (c === "0") {
            seenZero = true;
        } else if (seenZero) {
            return false;
        }
    }
    return true;
}
