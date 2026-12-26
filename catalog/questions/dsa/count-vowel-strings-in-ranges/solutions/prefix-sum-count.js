/**
 * @param {string[]} words
 * @param {number[][]} queries
 * @return {number[]}
 */
function vowelStrings(words, queries) {
    const isVowel = (c) => c === 'a' || c === 'e' || c === 'i' || c === 'o' || c === 'u';
    // running[i] is how many of the words before index i count.
    const running = new Array(words.length + 1).fill(0);
    for (let i = 0; i < words.length; i++) {
        const first = words[i][0];
        const last = words[i][words[i].length - 1];
        const adds = isVowel(first) && isVowel(last) ? 1 : 0;
        running[i + 1] = running[i] + adds;
    }
    const answers = [];
    for (const [l, r] of queries) {
        const upToR = running[r + 1];
        const beforeL = running[l];
        answers.push(upToR - beforeL);
    }
    return answers;
}
