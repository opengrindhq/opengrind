/**
 * @param {number[]} start
 * @param {number} d
 * @return {number}
 */
function maxPossibleScore(start, d) {
    const points = [...start].sort((a, b) => a - b);
    const n = points.length;
    const widest = Math.floor((points[n - 1] + d - points[0]) / (n - 1));  // an even share of the whole span
    let best = 0;
    for (let gap = 0; gap <= widest; gap++) {
        const picks = [points[0]];
        for (let i = 1; i < n; i++) {
            const last = picks[picks.length - 1];
            const least = last + gap;  // anything lower is too close to the last pick
            const end = points[i] + d;
            const pick = Math.max(points[i], least);
            if (pick > end) break;
            picks.push(pick);
        }
        if (picks.length === n) best = gap;  // wider than every gap that fit before it
    }
    return best;
}
