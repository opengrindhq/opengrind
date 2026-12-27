function kthSmallest(mat, k) {
    let sums = [0];
    for (const row of mat) {
        const merged = [];
        for (const s of sums) {
            for (const x of row) merged.push(s + x);
        }
        merged.sort((a, b) => a - b);
        // Only the k smallest sums so far can lead to the k smallest overall, so keep just those.
        sums = merged.slice(0, k);
    }
    return sums[k - 1];
}
