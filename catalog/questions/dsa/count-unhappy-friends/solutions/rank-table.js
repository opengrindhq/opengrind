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
    // rank[person][other] is where other sits in person's list. Smaller means liked more.
    const rank = Array.from({length: n}, () => new Array(n).fill(0));
    for (let person = 0; person < n; person++) {
        preferences[person].forEach((other, place) => { rank[person][other] = place; });
    }
    let unhappy = 0;
    for (let x = 0; x < n; x++) {
        // Only the people x ranks above its partner are worth checking.
        for (const u of preferences[x]) {
            if (u === partner[x]) break;
            const xRank = rank[u][x];
            const partnerRank = rank[u][partner[u]];
            if (xRank < partnerRank) {  // u would rather be with x too
                unhappy++;
                break;
            }
        }
    }
    return unhappy;
}
