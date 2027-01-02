/**
 * @param {string} s
 * @return {string}
 */
function makeLargestSpecial(s) {
    if (s.length === 0) return "";
    const pieces = [];
    let balance = 0;
    let start = 0;
    for (let i = 0; i < s.length; i++) {
        balance += s[i] === "1" ? 1 : -1;
        if (balance === 0) {
            const piece = s.slice(start, i + 1);
            const inside = makeLargestSpecial(piece.slice(1, -1));
            pieces.push("1" + inside + "0");
            start = i + 1;
        }
    }
    const ordered = [...pieces].sort((a, b) => (a < b ? 1 : a > b ? -1 : 0));
    const result = ordered.join("");
    return result;
}
