/**
 * @param {string[]} words
 * @param {number[][]} queries
 * @return {number[]}
 */
function vowelStrings(words, queries) {
    const isVowel = (c) => c === 'a' || c === 'e' || c === 'i' || c === 'o' || c === 'u';
    // running[i] counts the qualifying words among the first i words.
    const running = new Array(words.length + 1).fill(0);
    for (let i = 0; i < words.length; i++) {
        const word = words[i];
        const counts = isVowel(word[0]) && isVowel(word[word.length - 1]);
        running[i + 1] = running[i] + (counts ? 1 : 0);
    }
    return queries.map(([l, r]) => running[r + 1] - running[l]);
}
