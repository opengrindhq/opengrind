/**
 * @param {string} s
 * @return {string}
 */
function decodeSequence(s) {
    const kind = s.startsWith("000") ? "DNA" : "RNA";
    const table = " ACGTU";
    let decoded = "";
    for (let i = 3; i < s.length; i += 3) {
        decoded += table[parseInt(s.substring(i, i + 3), 2)];
    }
    return kind + ": " + decoded;
}
