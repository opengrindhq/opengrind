/**
 * @param {number[]} values
 * @return {string}
 */
function stoneGameIii(values) {
    const n = values.length;
    // rest[i] is the total of the piles from i to the end.
    const rest = new Array(n + 1).fill(0);
    for (let i = n - 1; i >= 0; i--) rest[i] = rest[i + 1] + values[i];
    // lead[i] is how far ahead the player to move can finish from pile i onward.
    const lead = new Array(n + 1).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        let best = -Infinity;
        for (let take = 1; take <= 3 && i + take <= n; take++) {
            best = Math.max(best, rest[i] - rest[i + take] - lead[i + take]);
        }
        lead[i] = best;
    }
    if (lead[0] > 0) return "Alice";
    if (lead[0] < 0) return "Bob";
    return "Tie";
}
