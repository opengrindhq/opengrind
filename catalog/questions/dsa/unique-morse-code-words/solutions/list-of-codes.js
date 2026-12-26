/**
 * @param {string[]} words
 * @return {number}
 */
function uniqueMorseRepresentations(words) {
    const morse = [".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---",
        "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.", "...", "-",
        "..-", "...-", ".--", "-..-", "-.--", "--.."];
    const codes = [];
    for (const word of words) {
        let code = "";
        for (const ch of word) {
            const piece = morse[ch.charCodeAt(0) - 97];
            code += piece;
        }
        let at = 0;
        while (at < codes.length && codes[at] !== code) {
            at++;
        }
        if (at === codes.length) {
            codes.push(code);
        }
    }
    return codes.length;
}
