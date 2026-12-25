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
        const options = [];  // how each choice, taking 1, 2 or 3 piles, would end
        for (let take = 1; take <= Math.min(3, n - i); take++) {
            const gain = rest[i] - rest[i + take];
            options.push(gain - lead[i + take]);
        }
        lead[i] = Math.max(...options);
    }
    if (lead[0] > 0) return "Alice";
    if (lead[0] < 0) return "Bob";
    return "Tie";
}
