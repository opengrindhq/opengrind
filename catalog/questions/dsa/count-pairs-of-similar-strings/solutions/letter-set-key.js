/**
 * @param {string[]} words
 * @return {number}
 */
function similarPairs(words) {
    const seen = new Map();  // letters -> how many earlier words use exactly those letters
    let pairs = 0;
    for (const word of words) {
        // One bit for each letter the word uses: a is bit 0, z is bit 25.
        let letters = 0;
        for (const c of word) {
            letters |= 1 << (c.charCodeAt(0) - 97);
        }
        const before = seen.get(letters) || 0;
        pairs += before;
        seen.set(letters, before + 1);
    }
    return pairs;
}
