/**
 * @param {string} sentence
 * @param {string} searchWord
 * @return {number}
 */
function isPrefixOfWord(sentence, searchWord) {
    const words = sentence.split(" ");
    for (let number = 1; number <= words.length; number++) {
        const word = words[number - 1];
        if (word.startsWith(searchWord)) {
            return number;
        }
    }
    return -1;
}
