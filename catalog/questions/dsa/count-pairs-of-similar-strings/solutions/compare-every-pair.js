// One bit for each letter the word uses: a is bit 0, z is bit 25.
function lettersOf(word) {
    let letters = 0;
    for (const c of word) {
        letters |= 1 << (c.charCodeAt(0) - 97);
    }
    return letters;
}

/**
 * @param {string[]} words
 * @return {number}
 */
function similarPairs(words) {
    let pairs = 0;
    for (let i = 0; i < words.length - 1; i++) {
        for (let j = i + 1; j < words.length; j++) {
            const left = lettersOf(words[i]);
            const right = lettersOf(words[j]);
            if (left === right) {
                pairs++;
            }
        }
    }
    return pairs;
}
