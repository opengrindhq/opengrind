/**
 * @param {number} n
 * @param {number[][]} preferences
 * @param {number[][]} pairs
 * @return {number}
 */
function unhappyFriends(n, preferences, pairs) {
    const partner = new Array(n).fill(0);
    for (const [a, b] of pairs) {
        partner[a] = b;
        partner[b] = a;
    }
    // rank[u][v] is where v sits in u's list. Smaller means u likes v more.
    const rank = Array.from({length: n}, () => new Array(n).fill(0));
    for (let u = 0; u < n; u++) {
        preferences[u].forEach((v, position) => { rank[u][v] = position; });
    }
    let unhappy = 0;
    for (let x = 0; x < n; x++) {
        for (const u of preferences[x]) {
            if (u === partner[x]) break;
            if (rank[u][x] < rank[u][partner[u]]) {
                unhappy++;
                break;
            }
        }
    }
    return unhappy;
}
