/**
 * @param {number[][]} intervals
 * @return {number[]}
 */
function paintNewArea(intervals) {
    const pts = [];
    for (const [s, e] of intervals) pts.push(s, e);
    pts.sort((a, b) => a - b);
    const coords = pts.filter((v, i) => i === 0 || v !== pts[i - 1]);
    const index = new Map(coords.map((v, i) => [v, i]));
    const parent = Array.from({length: coords.length}, (_, i) => i);
    const find = (cell) => {
        while (parent[cell] !== cell) {
            parent[cell] = parent[parent[cell]];
            cell = parent[cell];
        }
        return cell;
    };
    const result = [];
    for (const [start, end] of intervals) {
        const first = index.get(start);
        const last = index.get(end);
        let total = 0;
        let k = find(first);
        while (k < last) {
            const gained = coords[k + 1] - coords[k];
            total += gained;
            const after = k + 1;
            parent[k] = after;
            k = find(after);
        }
        result.push(total);
    }
    return result;
}
