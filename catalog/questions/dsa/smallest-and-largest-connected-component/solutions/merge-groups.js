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
        for (const end of [u, v]) {
            if (!parent.has(end)) {
                parent.set(end, end);
                size.set(end, 1);
            }
        }
        let ru = find(u), rv = find(v);
        if (ru !== rv) {
            if (size.get(ru) < size.get(rv)) [ru, rv] = [rv, ru];
            const kept = size.get(ru), moved = size.get(rv);
            const total = kept + moved;
            parent.set(rv, ru);
            size.set(ru, total);
        }
    }
    let smallest = parent.size, largest = 0;  // no group is bigger than all the nodes
    for (const [node, above] of parent) {
        const count = size.get(node);
        if (above === node && count >= 2) {
            smallest = Math.min(smallest, count);
            largest = Math.max(largest, count);
        }
    }
    return [smallest, largest];
}
