/**
 * @param {string} firstWord
 * @param {string} secondWord
 * @param {string} targetWord
 * @return {boolean}
 */
function isSumEqual(firstWord, secondWord, targetWord) {
    const value = (word) => {
        let number = 0;
        for (const letter of word) {
            number = number * 10 + (letter.charCodeAt(0) - 97);
        }
        return number;
    };
    return value(firstWord) + value(secondWord) === value(targetWord);
}
