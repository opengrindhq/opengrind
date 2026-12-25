/**
 * @param {string[]} words
 * @return {string[]}
 */
function commonChars(words) {
    const countLetters = (word) => {
        const table = new Array(26).fill(0);
        for (const ch of word) table[ch.charCodeAt(0) - 97]++;
        return table;
    };
    let least = countLetters(words[0]); // the fewest copies of each letter in any word so far
    for (let w = 1; w < words.length; w++) {
        const here = countLetters(words[w]);
        least = least.map((v, i) => Math.min(v, here[i]));
    }
    const answer = [];
    for (let i = 0; i < 26; i++) {
        const letter = String.fromCharCode(97 + i);
        for (let t = 0; t < least[i]; t++) answer.push(letter);
    }
    return answer;
}
