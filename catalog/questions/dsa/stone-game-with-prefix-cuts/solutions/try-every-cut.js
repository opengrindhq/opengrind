function scoreDifference(stones) {
    const n = stones.length;
    const prefix = new Array(n);
    let total = 0;
    for (let i = 0; i < n; i++) {
        total += stones[i];
        prefix[i] = total;
    }
    // lead[last]: how far ahead the player to move finishes when stones 0..last are already one merged stone.
    const lead = new Array(n).fill(0);
    for (let last = n - 2; last >= 0; last--) {
        const nearest = last + 1;
        let k = n - 1;
        let best = prefix[k]; // take everything: the other player has no move left
        while (k > nearest) {
            k--;
            const worth = prefix[k] - lead[k];
            best = Math.max(best, worth);
        }
        lead[last] = best;
    }
    return lead[0];
}
