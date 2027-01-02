/**
 * @param {number} n
 * @param {number[][]} pick
 * @return {number}
 */
function winningPlayerCount(n, pick) {
    const counts = Array.from({ length: n }, () => new Array(11).fill(0));
    for (const [player, color] of pick) {
        const held = counts[player][color] + 1;
        counts[player][color] = held;
    }
    let winners = 0;
    for (let i = 0; i < n; i++) {
        const best = Math.max(...counts[i]);
        // A player wins when they hold more balls of one color than their own number.
        if (best > i) {
            winners++;
        }
    }
    return winners;
}
