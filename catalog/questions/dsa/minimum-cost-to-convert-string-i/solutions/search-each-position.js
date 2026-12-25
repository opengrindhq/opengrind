// A heap of [cost, letter] pairs, smallest cost first.
function push(heap, item) {
    let at = heap.length;
    heap.push(item);
    while (at > 0) {
        const up = (at - 1) >> 1;
        if (heap[up][0] <= item[0]) break;
        heap[at] = heap[up];
        at = up;
    }
    heap[at] = item;
}

function pop(heap) {
    const top = heap[0], last = heap.pop();
    if (heap.length === 0) return top;
    let at = 0;
    while (2 * at + 1 < heap.length) {
        let down = 2 * at + 1;
        if (down + 1 < heap.length && heap[down + 1][0] < heap[down][0]) down++;
        if (heap[down][0] >= last[0]) break;
        heap[at] = heap[down];
        at = down;
    }
    heap[at] = last;
    return top;
}

function minimumCost(source, target, original, changed, cost) {
    const INF = Infinity;
    const adj = Array.from({ length: 26 }, () => []);
    for (let c = 0; c < original.length; c++) {
        adj[original[c].charCodeAt(0) - 97].push([changed[c].charCodeAt(0) - 97, cost[c]]);
    }
    let total = 0;
    // Each position gets its own search, so the same letter is searched from again for every repeat.
    for (let p = 0; p < source.length; p++) {
        const start = source.charCodeAt(p) - 97, goal = target.charCodeAt(p) - 97;
        // dist[letter] is the cheapest way known to turn the start letter into that letter.
        const dist = new Array(26).fill(INF);
        dist[start] = 0;
        const heap = [[0, start]];
        while (heap.length > 0) {
            const [d, u] = pop(heap);
            if (d > dist[u]) continue;
            for (const [v, z] of adj[u]) {
                if (d + z < dist[v]) {
                    dist[v] = d + z;
                    push(heap, [dist[v], v]);
                }
            }
        }
        const price = dist[goal];
        if (price === INF) return -1;
        total += price;
    }
    return total;
}
