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
            const right = word.length - 1 - i; // letters to its right
            let place = 1;
            for (let k = 0; k < right; k++) {
                place *= 10;
            }
            const part = digit * place;
            number += part;
        }
        numbers[w] = number;
    }
    const total = numbers[0] + numbers[1];
    return total === numbers[2];
}
