function minDays(points, k) {
    // The best cell is never outside the smallest box that holds every start.
    const xs = points.map(([x]) => x), ys = points.map(([, y]) => y);
    const left = Math.min(...xs), right = Math.max(...xs);
    const bottom = Math.min(...ys), top = Math.max(...ys);

    let days = -1, best = 0;
    while (best < k) {
        days++;
        const held = []; // held[y - bottom][x - left] is how many variants cell (x, y) holds on this day
        for (let y = bottom; y <= top; y++) {
            const row = new Uint8Array(right - left + 1);
            for (let x = left; x <= right; x++) {
                let count = 0;
                for (const [a, b] of points) {
                    if (Math.abs(x - a) + Math.abs(y - b) <= days) count++;
                }
                row[x - left] = count;
                best = Math.max(best, count);
            }
            held.push(row);
        }
    }
    return days;
}
