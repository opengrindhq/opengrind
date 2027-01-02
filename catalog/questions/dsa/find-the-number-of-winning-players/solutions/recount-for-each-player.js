/**
 * @param {number} n
 * @param {number[][]} pick
 * @return {number}
 */
function winningPlayerCount(n, pick) {
    let winners = 0;
    for (let i = 0; i < n; i++) {
        const held = new Array(11).fill(0); // how many balls of each color player i holds
        for (const [player, color] of pick) {
            if (player === i) {
                held[color]++;
            }
        }
        const best = Math.max(...held);
        if (best > i) {
            winners++;
        }
    }
    return winners;
}
