/**
 * @param {string[]} words
 * @return {number[]}
 */
function sumPrefixScores(words) {
    const answer = [];
    for (const word of words) {
        let total = 0;
        for (let length = 1; length <= word.length; length++) {
            const prefix = word.slice(0, length);
            const matches = [];
            for (let i = 0; i < words.length; i++) {
                if (words[i].startsWith(prefix)) matches.push(i);
            }
            const score = matches.length;
            total += score;
        }
        answer.push(total);
    }
    return answer;
}
