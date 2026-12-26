/**
 * @param {string[]} words
 * @return {number}
 */
function uniqueMorseRepresentations(words) {
    const morse = [".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---",
        "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.", "...", "-",
        "..-", "...-", ".--", "-..-", "-.--", "--.."];
    const seen = new Set();
    for (const word of words) {
        let code = "";
        for (const ch of word) {
            const piece = morse[ch.charCodeAt(0) - 97];
            code += piece;
        }
        seen.add(code);
    }
    return seen.size;
}
