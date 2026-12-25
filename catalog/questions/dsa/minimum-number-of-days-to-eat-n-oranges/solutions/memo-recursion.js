/**
 * @param {number} n
 * @return {number}
 */
function minDays(n) {
    // Every pile reached from n is n divided by some product of 2s and 3s, rounded down: a few hundred at most.
    const memo = new Map([[0, 0], [1, 1]]);

    const days = (pile) => {
        if (memo.has(pile)) return memo.get(pile);
        let best = pile;  // one orange a day always works
        for (const parts of [2, 3]) {
            const extra = pile % parts;              // eaten one a day, so the rest splits evenly
            const kept = Math.floor(pile / parts);   // what the bite leaves: a half or a third
            const after = days(kept);
            const total = extra + 1 + after;
            best = Math.min(best, total);
        }
        memo.set(pile, best);
        return best;
    };

    const result = days(n);
    return result;
}
