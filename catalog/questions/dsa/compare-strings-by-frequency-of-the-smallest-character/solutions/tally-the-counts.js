/**
 * @param {string[]} queries
 * @param {string[]} words
 * @return {number[]}
 */
function numSmallerByFrequency(queries, words) {
    // How many copies of the smallest letter a string has.
    const smallestFrequency = (s) => {
        const smallest = [...s].sort()[0];
        return [...s].filter((ch) => ch === smallest).length;
    };
    // tally[k] is how many words have exactly k copies of their smallest letter. Strings are at most 10 long.
    const tally = new Array(12).fill(0);
    const bigger = new Array(12).fill(0);
    for (const w of words) {
        tally[smallestFrequency(w)]++;
    }
    // bigger[k] is how many words have a count greater than k.
    for (let k = 10; k >= 0; k--) {
        bigger[k] = bigger[k + 1] + tally[k + 1];
    }
    return queries.map((q) => bigger[smallestFrequency(q)]);
}
