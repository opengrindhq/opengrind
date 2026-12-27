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
        const copies = (counts.get(mask) || 0) + 1;
        counts.set(mask, copies);
    }

    return puzzles.map((puzzle) => {
        const first = 1 << (puzzle.charCodeAt(0) - 97);
        const rest = letterMask(puzzle.slice(1));
        let total = 0;
        let sub = rest;
        while (true) {
            const candidate = sub | first;
            if (counts.has(candidate)) {
                const found = counts.get(candidate);
                total += found;
            }
            if (sub === 0) break;
            sub = (sub - 1) & rest;
        }
        return total;
    });
}
