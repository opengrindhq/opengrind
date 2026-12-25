/**
 * @param {number[]} values
 * @return {string}
 */
function stoneGameIii(values) {
    const n = values.length;
    // The most the player to move from pile i can finish ahead of the other.
    function lead(i) {
        if (i === n) return 0;
        let best = -Infinity;
        let gain = 0;
        for (let take = 1; take <= 3 && i + take <= n; take++) {
            gain += values[i + take - 1];
            const after = i + take;  // where the other player starts
            const theirs = lead(after);  // how far ahead the other player finishes on the rest
            const result = gain - theirs;
            best = Math.max(best, result);
        }
        return best;
    }
    const first = lead(0);
    if (first > 0) return "Alice";
    if (first < 0) return "Bob";
    return "Tie";
}
