/**
 * @param {string} text
 * @return {number}
 */
function longestRepeatingSubsequence(text) {
    const n = text.length;

    // i and j are the next index each copy may use.
    function best(i, j) {
        if (i === n || j === n) {
            return 0;
        }
        const skipFirst = best(i + 1, j);
        const skipSecond = best(i, j + 1);
        let take = 0;
        if (i !== j && text[i] === text[j]) {
            // The same letter at two indexes: both copies use it.
            take = 1 + best(i + 1, j + 1);
        }
        const answer = Math.max(skipFirst, skipSecond, take);
        return answer;
    }

    return best(0, 0);
}
