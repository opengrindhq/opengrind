/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number[]} disappear
 * @return {number[]}
 */
function minimumTime(n, edges, disappear) {
    const graph = Array.from({ length: n }, () => []);
    for (const [u, v, length] of edges) {
        graph[u].push([v, length]);
        graph[v].push([u, length]);
    }

    // A small binary min-heap of [time, junction] pairs.
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent][0] <= heap[i][0]) {
                break;
            }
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
                const left = 2 * i + 1, right = left + 1;
                let smallest = i;
                if (left < heap.length && heap[left][0] < heap[smallest][0]) {
                    smallest = left;
                }
                if (right < heap.length && heap[right][0] < heap[smallest][0]) {
                    smallest = right;
                }
                if (smallest === i) {
                    break;
                }
                [heap[smallest], heap[i]] = [heap[i], heap[smallest]];
                i = smallest;
            }
        }
        return top;
    };

    const unreached = Infinity;
    const arrival = new Array(n).fill(unreached);
    arrival[0] = 0;
    push([0, 0]);
    while (heap.length > 0) {
        const [time, u] = pop();
        if (time !== arrival[u]) {
            continue;
        }
        for (const [v, length] of graph[u]) {
            const t = time + length;
            // Arriving at v is valid only strictly before v vanishes.
            if (t < disappear[v] && t < arrival[v]) {
                arrival[v] = t;
                push([t, v]);
            }
        }
    }
    return arrival.map((t) => (t === unreached ? -1 : t));
}
