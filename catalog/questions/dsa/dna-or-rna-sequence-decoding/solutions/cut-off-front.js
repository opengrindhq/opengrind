/**
 * @param {string} s
 * @return {string}
 */
function decodeSequence(s) {
    const head = s.substring(0, 3);
    const kind = head === "000" ? "DNA" : "RNA";
    const decoded = [];
    let rest = s.substring(3);
    while (rest !== "") {
        const block = rest.substring(0, 3);
        if (block === "001") {
            decoded.push("A");
        } else if (block === "010") {
            decoded.push("C");
        } else if (block === "011") {
            decoded.push("G");
        } else if (block === "100") {
            decoded.push("T");
        } else {
            decoded.push("U");
        }
        rest = rest.substring(3);
    }
    return kind + ": " + decoded.join("");
}
