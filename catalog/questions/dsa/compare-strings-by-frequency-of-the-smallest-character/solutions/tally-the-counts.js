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
    // tally[k] is how many words have count k. Strings are at most 10 long; slot 11 stays 0.
    const tally = new Array(12).fill(0);
    for (const word of words) {
        const fWord = smallestFrequency(word);
        tally[fWord]++;
    }
    // bigger[k] is how many words have a count greater than k.
    const bigger = new Array(12).fill(0);
    for (let k = 10; k >= 0; k--) {
        const above = k + 1;
        bigger[k] = bigger[above] + tally[above];
    }
    const answer = [];
    for (const query of queries) {
        const fQuery = smallestFrequency(query);
        answer.push(bigger[fQuery]);
    }
    return answer;
}
