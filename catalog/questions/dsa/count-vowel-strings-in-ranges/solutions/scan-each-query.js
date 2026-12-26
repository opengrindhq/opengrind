/**
 * @param {string[]} words
 * @param {number[][]} queries
 * @return {number[]}
 */
function vowelStrings(words, queries) {
    const isVowel = (c) => c === 'a' || c === 'e' || c === 'i' || c === 'o' || c === 'u';
    const answers = [];
    for (const [l, r] of queries) {
        let total = 0;
        for (let i = l; i <= r; i++) {
            const first = words[i][0];
            const last = words[i][words[i].length - 1];
            const counts = isVowel(first) && isVowel(last);
            if (counts) total++;
        }
        answers.push(total);
    }
    return answers;
}
