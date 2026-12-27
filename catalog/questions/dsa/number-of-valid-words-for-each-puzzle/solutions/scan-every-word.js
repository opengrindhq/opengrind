/**
 * @param {string[]} words
 * @param {string[]} puzzles
 * @return {number[]}
 */
function findNumOfValidWords(words, puzzles) {
    const answer = [];
    for (const puzzle of puzzles) {
        const first = puzzle[0];
        const allowed = new Set(puzzle);
        let count = 0;
        for (const word of words) {
            const letters = new Set(word);
            const extra = [...letters].filter((ch) => !allowed.has(ch));
            const hasFirst = letters.has(first);
            if (hasFirst && extra.length === 0) count++;
        }
        answer.push(count);
    }
    return answer;
}
