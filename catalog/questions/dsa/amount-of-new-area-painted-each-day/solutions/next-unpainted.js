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
    const find = (k) => {
        while (parent[k] !== k) {
            parent[k] = parent[parent[k]];
            k = parent[k];
        }
        return k;
    };
    const result = [];
    for (const [start, end] of intervals) {
        const last = index.get(end);
        let total = 0;
        let k = find(index.get(start));
        while (k < last) {
            total += coords[k + 1] - coords[k];
            parent[k] = k + 1;
            k = find(k + 1);
        }
        result.push(total);
    }
    return result;
}
