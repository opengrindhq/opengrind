/**
 * @param {string[]} words
 * @param {string[]} puzzles
 * @return {number[]}
 */
function findNumOfValidWords(words, puzzles) {
    const letterMask = (text) => {
        let mask = 0;
        for (const ch of new Set(text)) {
            mask |= 1 << (ch.charCodeAt(0) - 97);
        }
        return mask;
    };

    const counts = new Map();
    for (const word of words) {
        const mask = letterMask(word);
        counts.set(mask, (counts.get(mask) || 0) + 1);
    }

    return puzzles.map((puzzle) => {
        const first = 1 << (puzzle.charCodeAt(0) - 97);
        const rest = letterMask(puzzle.slice(1));
        let total = 0;
        let sub = rest;
        while (true) {
            total += counts.get(sub | first) || 0;
            if (sub === 0) break;
            sub = (sub - 1) & rest;
        }
        return total;
    });
}
