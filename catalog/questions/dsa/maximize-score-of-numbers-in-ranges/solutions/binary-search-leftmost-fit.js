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
        const gap = Math.floor((low + high + 1) / 2);
        // Place each number as far left as the gap allows, and check it still lies in its range.
        let previous = points[0], fits = true;
        for (let i = 1; i < n && fits; i++) {
            const spot = Math.max(points[i], previous + gap);
            if (spot > points[i] + d) fits = false;
            previous = spot;
        }
        if (fits) low = gap;
        else high = gap - 1;
    }
    return low;
}
