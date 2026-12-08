/**
 * @param {string} s
 * @return {string}
 */
function makeLargestSpecial(s) {
    const pieces = [];
    let balance = 0;
    let start = 0;
    for (let i = 0; i < s.length; i++) {
        balance += s[i] === "1" ? 1 : -1;
        if (balance === 0) {
            pieces.push("1" + makeLargestSpecial(s.slice(start + 1, i)) + "0");
            start = i + 1;
        }
    }
    pieces.sort((a, b) => (a < b ? 1 : a > b ? -1 : 0));
    return pieces.join("");
}
