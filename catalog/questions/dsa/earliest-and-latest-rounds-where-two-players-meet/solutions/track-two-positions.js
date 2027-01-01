/**
 * @param {number} n
 * @param {number} firstPlayer
 * @param {number} secondPlayer
 * @return {number[]}
 */
function earliestAndLatest(n, firstPlayer, secondPlayer) {
    const memo = new Map();

    const nextPlaces = (size, first, second) => {
        const ours = [first, second];
        let places = new Map([["1,2", [1, 2]]]); // where our two would stand if nobody else went on
        for (let i = 1; i <= Math.floor((size + 1) / 2); i++) {
            const j = size + 1 - i; // the opponent of i; the middle place is its own
            if (ours.includes(i) || ours.includes(j)) continue; // ours wins, and nobody else goes on
            const pushed = new Map();
            for (const [x, y] of places.values()) {
                for (const p of [i, j]) {
                    // The winner p pushes back each of ours that stands behind it.
                    const dx = p < first ? 1 : 0, dy = p < second ? 1 : 0;
                    pushed.set(`${x + dx},${y + dy}`, [x + dx, y + dy]);
                }
            }
            places = pushed;
        }
        return [...places.values()];
    };

    // Rounds until our two meet, as [earliest, latest], from a row of this size.
    const solve = (size, first, second) => {
        if (first + second === size + 1) return [1, 1];
        const key = `${size},${first},${second}`;
        if (memo.has(key)) return memo.get(key);
        const half = Math.floor((size + 1) / 2);
        let early = size, late = 0;
        for (const [x, y] of nextPlaces(size, first, second)) {
            const [soonest, last] = solve(half, x, y);
            early = Math.min(early, soonest);
            late = Math.max(late, last);
        }
        const result = [early + 1, late + 1];
        memo.set(key, result);
        return result;
    };

    return solve(n, firstPlayer, secondPlayer);
}
