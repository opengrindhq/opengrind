/**
 * @param {string} sentence
 * @param {string} searchWord
 * @return {number}
 */
function isPrefixOfWord(sentence, searchWord) {
    const m = searchWord.length;
    let number = 1;
    let start = 0;
    while (start < sentence.length) {
        let end = sentence.indexOf(" ", start);
        if (end === -1) {
            end = sentence.length;
        }
        // The word must be long enough, and each of its first letters must agree with the search word.
        if (end - start >= m) {
            let k = 0;
            while (k < m && sentence[start + k] === searchWord[k]) {
                k++;
            }
            if (k === m) {
                return number;
            }
        }
        number++;
        start = end + 1;
    }
    return -1;
}
