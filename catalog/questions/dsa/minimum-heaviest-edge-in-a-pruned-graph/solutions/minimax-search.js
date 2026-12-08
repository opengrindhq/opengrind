/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number} threshold
 * @return {number}
 */
function minMaxWeight(n, edges, threshold) {
    const reverse = Array.from({ length: n }, () => []);
    for (const [a, b, w] of edges) reverse[b].push([a, w]);
    const INF = Number.MAX_SAFE_INTEGER;
    const best = new Array(n).fill(INF);
    best[0] = 0;
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent][0] <= heap[i][0]) break;
            [heap[parent], heap[i]] = [heap[i], heap[parent]];
            i = parent;
        }
    };
    const pop = () => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let i = 0;
            for (;;) {
                const left = 2 * i + 1;
                const right = left + 1;
                let smallest = i;
                if (left < heap.length && heap[left][0] < heap[smallest][0]) smallest = left;
                if (right < heap.length && heap[right][0] < heap[smallest][0]) smallest = right;
                if (smallest === i) break;
                [heap[smallest], heap[i]] = [heap[i], heap[smallest]];
                i = smallest;
            }
        }
        return top;
    };
    push([0, 0]);
    while (heap.length > 0) {
        const [cost, node] = pop();
        if (cost > best[node]) continue;
        for (const [prev, w] of reverse[node]) {
            const cand = Math.max(cost, w);
            if (cand < best[prev]) {
                best[prev] = cand;
                push([cand, prev]);
            }
        }
    }
    let worst = 0;
    for (const b of best) worst = Math.max(worst, b);
    return worst === INF ? -1 : worst;
}
