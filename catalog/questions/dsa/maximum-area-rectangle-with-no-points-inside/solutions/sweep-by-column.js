// The latest line stored at the places lo up to hi - 1 of the tree's bottom row.
function latestBetween(tree, lo, hi) {
    let latest = -1;
    while (lo < hi) {
        if (lo & 1) latest = Math.max(latest, tree[lo++]);
        if (hi & 1) latest = Math.max(latest, tree[--hi]);
        lo >>= 1;
        hi >>= 1;
    }
    return latest;
}

function maxRectangleArea(x_coord, y_coord) {
    const points = x_coord.map((x, k) => [x, y_coord[k]]);
    points.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    const ys = [...new Set(y_coord)].sort((a, b) => a - b);
    const place = new Map();
    ys.forEach((y, k) => place.set(y, k));
    let size = 1;
    while (size < ys.length) size *= 2;
    // last holds, for each height, the latest line with a point there (-1 for none).
    // tree holds the same for each range of heights.
    const last = new Array(ys.length).fill(-1);
    const tree = new Array(2 * size).fill(-1);
    let best = -1;
    let start = 0;
    while (start < points.length) {
        const line = points[start][0];
        let end = start;
        while (end < points.length && points[end][0] === line) end++;
        // Only neighbours on this line can form a right side.
        for (let k = start; k + 1 < end; k++) {
            const bottom = points[k][1], top = points[k + 1][1];
            const low = place.get(bottom), high = place.get(top);
            const left = last[low], leftTop = last[high];
            // Both left corners must be the latest points at their heights.
            if (left < 0 || leftTop !== left) continue;
            // No height strictly between may have a point on the left line or after it.
            const between = latestBetween(tree, low + 1 + size, high + size);
            if (between >= left) continue;
            const area = (line - left) * (top - bottom);
            best = Math.max(best, area);
        }
        // Store the line only after its own pairs are checked.
        for (let k = start; k < end; k++) {
            const at = place.get(points[k][1]);
            last[at] = line;
            for (let node = at + size; node > 0; node >>= 1) tree[node] = line;
        }
        start = end;
    }
    return best;
}
