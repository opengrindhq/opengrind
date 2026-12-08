function maxRatingSum(ratings) {
    const NEG = -1e12;
    let taken = 0, skipped = NEG;
    for (const r of ratings) {
        const next = Math.max(taken, skipped) + r;
        skipped = taken;
        taken = next;
    }
    return Math.max(taken, skipped);
}
