function findMinimumOperations(s1, s2, s3) {
    const total = s1.length + s2.length + s3.length;
    const limit = Math.min(s1.length, s2.length, s3.length);
    for (let keep = limit; keep > 0; keep--) {
        const start1 = s1.slice(0, keep), start2 = s2.slice(0, keep), start3 = s3.slice(0, keep);
        const moves = total - 3 * keep;
        // Longest first: the first length that works deletes the fewest letters.
        if (start1 === start2 && start2 === start3) return moves;
    }
    return -1;
}
