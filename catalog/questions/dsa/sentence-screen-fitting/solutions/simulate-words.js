/**
 * @param {string[]} sentence
 * @param {number} rows
 * @param {number} cols
 * @return {number}
 */
function countSentenceFits(sentence, rows, cols) {
    const n = sentence.length;
    let copies = 0;
    let word = 0;
    for (let line = 0; line < rows; line++) {
        let room = cols;
        let first = true;
        while (true) {
            const typed = sentence[word];
            // Every word on a line but the first needs a space before it.
            const space = first ? 0 : 1;
            const need = space + typed.length;
            if (need > room) break;
            room -= need;
            first = false;
            if (word === n - 1) copies++;
            word = (word + 1) % n;
        }
    }
    return copies;
}
