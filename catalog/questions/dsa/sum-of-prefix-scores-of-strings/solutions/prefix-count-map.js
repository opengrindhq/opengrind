/**
 * @param {string[]} words
 * @return {number[]}
 */
function sumPrefixScores(words) {
    const counts = new Map();
    for (const word of words) {
        for (let length = 1; length <= word.length; length++) {
            const prefix = word.slice(0, length);
            counts.set(prefix, (counts.get(prefix) ?? 0) + 1);
        }
    }
    const answer = [];
    for (const word of words) {
        let total = 0;
        for (let length = 1; length <= word.length; length++) {
            const prefix = word.slice(0, length);
            total += counts.get(prefix);
        }
        answer.push(total);
    }
    return answer;
}
