/**
 * @param {string} s
 * @return {string}
 */
function minRemoveToMakeValid(s) {
    const drop = new Array(s.length).fill(false);
    let balance = 0;  // open brackets seen and not yet closed
    // Left to right: a closing bracket that finds none waiting has no partner, so drop it.
    for (let i = 0; i < s.length; i++) {
        if (s[i] === "(") {
            balance++;
        } else if (s[i] === ")") {
            if (balance === 0) drop[i] = true;
            else balance--;
        }
    }
    let extra = balance;  // opening brackets that are too many
    // Right to left: drop that many, rightmost first.
    for (let i = s.length - 1; i >= 0 && extra > 0; i--) {
        if (s[i] === "(") {
            drop[i] = true;
            extra--;
        }
    }
    let out = "";
    for (let i = 0; i < s.length; i++) {
        if (!drop[i]) out += s[i];
    }
    return out;
}
