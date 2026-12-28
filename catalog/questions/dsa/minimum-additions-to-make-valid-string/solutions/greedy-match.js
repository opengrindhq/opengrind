/**
 * @param {string} word
 * @return {number}
 */
function addMinimum(word) {
    let expected = 0;  // the position in abc that the next letter of the word has to land on
    let added = 0;
    for (const ch of word) {
        const letter = ch.charCodeAt(0) - 97;
        // The letters from the expected position forward to this one, going around the cycle, must be inserted.
        const gap = ((letter - expected) % 3 + 3) % 3;
        added += gap;
        expected = (letter + 1) % 3;
    }
    // Finish the last block of abc.
    const tail = (3 - expected) % 3;
    added += tail;
    return added;
}
