function mostPoints(questions) {
    const n = questions.length;
    // best[i] is the most points that can still be earned from question i onward.
    const best = new Array(n + 1).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        const [points, brainpower] = questions[i];
        const skip = best[i + 1];
        const solve = points + best[Math.min(n, i + brainpower + 1)];
        best[i] = Math.max(skip, solve);
    }
    return best[0];
}
