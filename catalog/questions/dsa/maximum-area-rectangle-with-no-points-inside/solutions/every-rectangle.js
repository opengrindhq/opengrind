function maxRectangleArea(x_coord, y_coord) {
    const n = x_coord.length;
    // One number for each point: y is below 100,000,000, and the result stays an exact integer.
    const key = (x, y) => x * 100000000 + y;
    const present = new Set();
    for (let k = 0; k < n; k++) present.add(key(x_coord[k], y_coord[k]));
    let best = -1;
    // Take each point as the bottom left corner, with each point as the top right one.
    for (let a = 0; a < n; a++) {
        for (let b = 0; b < n; b++) {
            const left = x_coord[a], bottom = y_coord[a], right = x_coord[b], top = y_coord[b];
            if (left >= right || bottom >= top) continue;
            if (!present.has(key(left, top)) || !present.has(key(right, bottom))) continue;
            const area = (right - left) * (top - bottom);
            // Points inside or on the edges, besides the four corners.
            let others = -4;
            for (let k = 0; k < n; k++) {
                const x = x_coord[k], y = y_coord[k];
                if (left <= x && x <= right && bottom <= y && y <= top) others++;
            }
            if (others === 0) best = Math.max(best, area);
        }
    }
    return best;
}
