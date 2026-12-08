function matrixSum(nums) {
    const rows = nums.map((row) => [...row].sort((a, b) => b - a));
    const width = Math.max(...rows.map((row) => row.length));
    let score = 0;
    for (let j = 0; j < width; j++) {
        let best = 0;
        for (const row of rows) {
            if (j < row.length) best = Math.max(best, row[j]);
        }
        score += best;
    }
    return score;
}
