function mostPoints(questions) {
    const n = questions.length;

    // The most points that can still be earned from question i onward.
    function bestFrom(i) {
        if (i >= n) return 0;
        const [points, brainpower] = questions[i];
        const skip = bestFrom(i + 1);
        // Solving question i blocks the next brainpower questions, so land is the first one still open.
        const land = i + brainpower + 1;
        const rest = bestFrom(land);
        const solve = points + rest;
        const best = Math.max(skip, solve);
        return best;
    }

    return bestFrom(0);
}
