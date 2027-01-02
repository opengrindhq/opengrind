/**
 * @param {number[]} start
 * @param {number} d
 * @return {number}
 */
function maxPossibleScore(start, d) {
    const points = [...start].sort((a, b) => a - b);
    const n = points.length;
    let low = 0, high = Math.floor((points[n - 1] + d - points[0]) / (n - 1));
    while (low < high) {
        const gap = Math.floor((low + high + 1) / 2);  // round up, so moving low onto gap always shrinks the range
        const picks = [points[0]];
        for (let i = 1; i < n; i++) {
            const last = picks[picks.length - 1];
            const least = last + gap;  // anything lower is too close to the last pick
            const end = points[i] + d;
            const pick = Math.max(points[i], least);
            if (pick > end) break;
            picks.push(pick);
        }
        if (picks.length === n) low = gap;  // the same picks suit every narrower gap; this one may still be the widest
        else high = gap - 1;  // too wide, so every wider gap is too
    }
    return low;
}
