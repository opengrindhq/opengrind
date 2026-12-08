function scoreDifference(stones) {
    const n = stones.length;
    const prefix = new Array(n);
    let total = 0;
    for (let i = 0; i < n; i++) {
        total += stones[i];
        prefix[i] = total;
    }
    let best = prefix[n - 1];
    for (let i = n - 2; i >= 1; i--) {
        best = Math.max(best, prefix[i] - best);
    }
    return best;
}
