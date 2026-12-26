/**
 * @param {string[]} queries
 * @param {string[]} words
 * @return {number[]}
 */
function numSmallerByFrequency(queries, words) {
    // A string's count: how many copies of its smallest letter it has.
    const smallestFrequency = (s) => {
        const smallest = [...s].sort()[0];
        const count = [...s].filter((ch) => ch === smallest).length;
        return count;
    };
    const answer = [];
    for (const query of queries) {
        const fQuery = smallestFrequency(query);
        let biggerWords = 0; // words whose count is strictly bigger than the query's
        for (const word of words) {
            const fWord = smallestFrequency(word);
            if (fWord > fQuery) {
                biggerWords++;
            }
        }
        answer.push(biggerWords);
    }
    return answer;
}
