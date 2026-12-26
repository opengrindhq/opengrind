/**
 * @param {number} n
 * @return {number}
 */
function countDerangements(n) {
    const MOD = 1000000007;
    // Zero items have one derangement and one item has none; each step needs only the two counts before it.
    let prev2 = 1, prev1 = 0;
    for (let k = 2; k <= n; k++) {
        const places = k - 1;  // item k can take any place but its own
        const both = (prev1 + prev2) % MOD;
        const next = (places * both) % MOD;
        prev2 = prev1;
        prev1 = next;
    }
    return prev1;
}
