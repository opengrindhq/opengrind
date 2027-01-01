/**
 * @param {string} word
 * @return {number}
 */
function numberOfSpecialChars(word) {
    const smalls = [];
    const capitals = [];
    for (let i = 0; i < word.length; i++) {
        if (word[i] >= "a" && word[i] <= "z") {
            smalls.push(i);
        } else {
            capitals.push(i);
        }
    }
    const paired = new Set();
    const broken = new Set();
    for (const small of smalls) {
        const letter = word[small];
        for (const capital of capitals) {
            let gap = 0; // stays 0 when the two are different letters
            if (word[capital].toLowerCase() === letter) {
                gap = capital - small;
                paired.add(letter);
            }
            if (gap < 0) broken.add(letter);
        }
    }
    return paired.size - broken.size;
}
