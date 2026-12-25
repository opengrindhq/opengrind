/**
 * @param {number[]} piles
 * @return {number}
 */
function stoneGameIi(piles) {
    const n = piles.length;

    // The most stones the player to move gets from pile i onward, with no memory of earlier turns.
    function play(i, m) {
        if (i >= n) return 0;
        let rest = 0;
        for (let j = i; j < n; j++) rest += piles[j];
        let top = 0;
        for (let x = 1; x <= Math.min(2 * m, n - i); x++) {
            const theirs = play(i + x, Math.max(m, x)); // what the other player then gets
            const mine = rest - theirs;
            top = Math.max(top, mine);
        }
        return top;
    }

    return play(0, 1);
}
