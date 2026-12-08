/**
 * @param {number} n
 * @return {number}
 */
function minDays(n) {
    const memo = new Map([[0, 0], [1, 1]]);
    // Eat the leftover oranges one at a time, then take the half or the two thirds, and count that day.
    const days = (pile) => {
        if (!memo.has(pile)) {
            const halve = pile % 2 + days(Math.floor(pile / 2));
            const third = pile % 3 + days(Math.floor(pile / 3));
            memo.set(pile, 1 + Math.min(halve, third));
        }
        return memo.get(pile);
    };
    return days(n);
}
