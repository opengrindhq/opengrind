/**
 * @param {string} s
 * @return {string}
 */
function minRemoveToMakeValid(s) {
    const drop = new Array(s.length).fill(false);
    let balance = 0;  // open brackets seen and not yet closed
    // Left to right: a closing bracket with no open bracket before it can never match, so it goes.
    for (let i = 0; i < s.length; i++) {
        if (s[i] === "(") {
            balance++;
        } else if (s[i] === ")") {
            if (balance === 0) drop[i] = true;
            else balance--;
        }
    }
    // Right to left: whatever opening brackets are still unmatched go, rightmost first.
    for (let i = s.length - 1; i >= 0 && balance > 0; i--) {
        if (s[i] === "(") {
            drop[i] = true;
            balance--;
        }
    }
    let out = "";
    for (let i = 0; i < s.length; i++) {
        if (!drop[i]) out += s[i];
    }
    return out;
}
