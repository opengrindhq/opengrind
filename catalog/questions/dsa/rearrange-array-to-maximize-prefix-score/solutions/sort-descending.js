function maxScore(nums) {
    const sorted = [...nums].sort((a, b) => b - a);
    let total = 0;
    let score = 0;
    for (const x of sorted) {
        total += x;
        if (total > 0) score++;
    }
    return score;
}
