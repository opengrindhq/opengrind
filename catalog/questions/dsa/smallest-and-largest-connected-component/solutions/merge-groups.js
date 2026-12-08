/**
 * @param {number[][]} edges
 * @return {number[]}
 */
function componentSizeRange(edges) {
    const parent = new Map();
    const size = new Map();
    const find = (x) => {
        while (parent.get(x) !== x) {
            parent.set(x, parent.get(parent.get(x)));
            x = parent.get(x);
        }
        return x;
    };
    for (const [u, v] of edges) {
        for (const w of [u, v]) {
            if (!parent.has(w)) {
                parent.set(w, w);
                size.set(w, 1);
            }
        }
        let ru = find(u), rv = find(v);
        if (ru !== rv) {
            if (size.get(ru) < size.get(rv)) [ru, rv] = [rv, ru];
            parent.set(rv, ru);
            size.set(ru, size.get(ru) + size.get(rv));
        }
    }
    const sizes = [];
    for (const [w, p] of parent) {
        if (p === w && size.get(w) >= 2) sizes.push(size.get(w));
    }
    return [Math.min(...sizes), Math.max(...sizes)];
}
