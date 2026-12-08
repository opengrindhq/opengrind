function checkConstraints(constraints) {
    const zero = 26, scale = 30;
    const edges = [];
    for (const text of constraints) {
        const [left, op, right] = text.split(' ');
        const x = left.charCodeAt(0) - 97;
        let y = zero, k = 0;
        if (right[0] >= 'a' && right[0] <= 'z') {
            y = right.charCodeAt(0) - 97;
        } else {
            k = parseInt(right, 10);
        }
        let a, b, c, strict;
        if (op === '<') { a = x; b = y; c = k; strict = true; }
        else if (op === '<=') { a = x; b = y; c = k; strict = false; }
        else if (op === '>') { a = y; b = x; c = -k; strict = true; }
        else { a = y; b = x; c = -k; strict = false; }
        edges.push([b, a, scale * c - (strict ? 1 : 0)]);
    }
    const dist = new Array(27).fill(0);
    for (let pass = 0; pass < 28; pass++) {
        let changed = false;
        for (const [u, v, w] of edges) {
            if (dist[u] + w < dist[v]) {
                dist[v] = dist[u] + w;
                changed = true;
            }
        }
        if (!changed) return true;
    }
    return false;
}
