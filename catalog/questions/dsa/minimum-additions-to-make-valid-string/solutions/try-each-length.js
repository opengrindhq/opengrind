/**
 * @param {string} word
 * @return {number}
 */
function addMinimum(word) {
    for (let blocks = 1; ; blocks++) {
        const text = "abc".repeat(blocks);
        const spots = [];  // where each letter of the word lands in text
        for (let i = 0; i < text.length; i++) {
            if (spots.length < word.length && text[i] === word[spots.length]) {
                spots.push(i);
            }
        }
        if (spots.length === word.length) {
            const added = text.length - word.length;
            return added;
        }
    }
}
