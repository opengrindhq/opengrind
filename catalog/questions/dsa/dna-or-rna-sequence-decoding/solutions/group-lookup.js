/**
 * @param {string} s
 * @return {string}
 */
function decodeSequence(s) {
    const head = s.substring(0, 3);
    const kind = head === "000" ? "DNA" : "RNA";
    const table = " ACGTU";
    const decoded = [];
    for (let i = 3; i < s.length; i += 3) {
        const end = i + 3;
        const block = s.substring(i, end);
        const number = parseInt(block, 2);
        const letter = table[number];
        decoded.push(letter);
    }
    return kind + ": " + decoded.join("");
}
