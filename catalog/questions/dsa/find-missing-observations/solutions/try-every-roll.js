/**
 * @param {number[]} rolls
 * @param {number} mean
 * @param {number} n
 * @return {number[]}
 */
function missingRolls(rolls, mean, n) {
    const needed = mean * (rolls.length + n) - rolls.reduce((a, b) => a + b, 0);

    function fill(count, remaining) {
        if (count === 0) return remaining === 0 ? [] : null;
        for (let face = 1; face <= 6; face++) {
            const rest = fill(count - 1, remaining - face);
            if (rest !== null) return [face, ...rest];
        }
        return null;
    }

    const found = fill(n, needed);
    return found !== null ? found : [];
}
