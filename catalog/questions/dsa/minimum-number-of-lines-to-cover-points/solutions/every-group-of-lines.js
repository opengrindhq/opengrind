function minLines(points) {
    const n = points.length;
    if (n === 1) return 1;
    const full = (1 << n) - 1;
    // lines: every different line through two or more points, as the points on it, one bit for each
    const lines = [];
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const [x1, y1] = points[i], [x2, y2] = points[j];
            let line = 0;
            for (let k = 0; k < n; k++) {
                const [x, y] = points[k];
                if ((x2 - x1) * (y - y1) === (y2 - y1) * (x - x1)) line |= 1 << k;
            }
            if (!lines.includes(line)) lines.push(line);
        }
    }

    // Is there a group with `left` more lines, taken from start onward, that misses no point?
    function coversAll(start, left, group) {
        if (left === 0) {
            let covered = 0;
            for (const g of group) covered |= lines[g];
            const missed = full & ~covered;
            return missed === 0;
        }
        for (let g = start; g < lines.length; g++) {
            group.push(g);
            if (coversAll(g + 1, left - 1, group)) return true;
            group.pop();
        }
        return false;
    }

    let size = 1;
    while (!coversAll(0, size, [])) size++;
    return size;
}
