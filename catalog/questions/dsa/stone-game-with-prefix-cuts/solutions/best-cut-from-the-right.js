function scoreDifference(stones) {
    const n = stones.length;
    const prefix = new Array(n);
    let total = 0;
    for (let i = 0; i < n; i++) {
        total += stones[i];
        prefix[i] = total;
    }
    let best = prefix[n - 1]; // take everything: the other player has no move left
    for (let k = n - 2; k >= 1; k--) {
        const theirs = best; // cut at k, and the best of the later cuts is the other player's
        const worth = prefix[k] - theirs;
        best = Math.max(best, worth);
    }
    return best;
}
