/**
 * @param {string} firstWord
 * @param {string} secondWord
 * @param {string} targetWord
 * @return {boolean}
 */
function isSumEqual(firstWord, secondWord, targetWord) {
    const words = [firstWord, secondWord, targetWord];
    const numbers = [0, 0, 0]; // the number each word makes
    for (let w = 0; w < 3; w++) {
        const word = words[w];
        let number = 0;
        for (let i = 0; i < word.length; i++) {
            const digit = word.charCodeAt(i) - 97; // a is 0, j is 9
            const shifted = number * 10; // move the digits so far one place left
            number = shifted + digit;
        }
        numbers[w] = number;
    }
    const total = numbers[0] + numbers[1];
    return total === numbers[2];
}
