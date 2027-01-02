function fittestRows(oxygen) {
    // First pass: one score for each row.
    const scores = [];
    let best = 0;
    for (const row of oxygen) {
        let total = 0;
        for (const v of row) {
            const counted = v >= 1 && v <= 100 ? v : 0;
            total += counted;
        }
        const left = total % 3;
        const whole = (total - left) / 3;
        const score = left === 2 ? whole + 1 : whole; // 2 left over is past the half
        scores.push(score);
        best = Math.max(best, score);
    }
    if (best < 70) return [];
    // Second pass: every row that has the best score.
    const rows = [];
    for (let i = 0; i < scores.length; i++) {
        if (scores[i] === best) rows.push(i);
    }
    return rows;
}
