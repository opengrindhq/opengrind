/**
 * @param {number[][]} points
 * @return {number}
 */
function minimumDistance(points) {
    const n = points.length;
    const sums = new Array(n);
    const diffs = new Array(n);
    for (let i = 0; i < n; i++) {
        sums[i] = points[i][0] + points[i][1];
        diffs[i] = points[i][0] - points[i][1];
    }
    const lowSum = indexOfMin(sums), highSum = indexOfMax(sums);
    const lowDiff = indexOfMin(diffs), highDiff = indexOfMax(diffs);
    // Removing a point that is not an extreme in either list leaves both spreads as they were.
    const candidates = [lowSum, highSum, lowDiff, highDiff];
    let best = Infinity;
    for (const removed of candidates) {
        let sumLo = Infinity, sumHi = -Infinity, diffLo = Infinity, diffHi = -Infinity;
        for (let i = 0; i < n; i++) {
            if (i === removed) continue;
            sumLo = Math.min(sumLo, sums[i]);
            sumHi = Math.max(sumHi, sums[i]);
            diffLo = Math.min(diffLo, diffs[i]);
            diffHi = Math.max(diffHi, diffs[i]);
        }
        const sumSpread = sumHi - sumLo;
        const diffSpread = diffHi - diffLo;
        const widest = Math.max(sumSpread, diffSpread);
        best = Math.min(best, widest);
    }
    return best;
}

function indexOfMax(values) {
    let at = 0;
    for (let i = 1; i < values.length; i++) {
        if (values[i] > values[at]) at = i;
    }
    return at;
}

function indexOfMin(values) {
    let at = 0;
    for (let i = 1; i < values.length; i++) {
        if (values[i] < values[at]) at = i;
    }
    return at;
}
