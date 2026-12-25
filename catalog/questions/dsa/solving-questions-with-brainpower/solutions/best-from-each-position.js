function mostPoints(questions) {
    const n = questions.length;
    // best[i] is the most points that can still be earned from question i onward.
    const best = new Array(n + 1).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        const [points, brainpower] = questions[i];
        const skip = best[i + 1];
        // Solving question i blocks the next brainpower questions, so land is the first one still open.
        const land = Math.min(n, i + brainpower + 1);
        const rest = best[land];
        const solve = points + rest;
        best[i] = Math.max(skip, solve);
    }
    return best[0];
}
