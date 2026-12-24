/**
 * @param {string[]} sentence
 * @param {number} rows
 * @param {number} cols
 * @return {number}
 */
function countSentenceFits(sentence, rows, cols) {
    const n = sentence.length;
    for (const word of sentence) {
        if (word.length > cols) return 0;
    }
    // For a line that starts with each word: the word the next line starts with, and copies finished on it.
    const nextStart = new Array(n).fill(0);
    const finished = new Array(n).fill(0);
    for (let start = 0; start < n; start++) {
        let room = cols;
        let word = start;
        let first = true;
        while (true) {
            const need = sentence[word].length + (first ? 0 : 1);
            if (need > room) break;
            room -= need;
            first = false;
            if (word === n - 1) finished[start]++;
            word = (word + 1) % n;
        }
        // The word that did not fit waits, and starts the next line.
        const waiting = word;
        nextStart[start] = waiting;
    }
    let copies = 0;
    let word = 0;
    for (let line = 0; line < rows; line++) {
        const opener = word;
        copies += finished[opener];
        word = nextStart[opener];
    }
    return copies;
}
