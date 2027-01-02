/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {boolean[]}
 */
function markShortestEdges(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b, w] of edges) {
        adj[a].push([b, w]);
        adj[b].push([a, w]);
    }

    const heapPush = (heap, item) => {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent][0] <= heap[i][0]) break;
            [heap[parent], heap[i]] = [heap[i], heap[parent]];
            i = parent;
        }
    };

    const heapPop = (heap) => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let i = 0;
            for (;;) {
                const left = 2 * i + 1, right = left + 1;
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

    const shortestFrom = (source) => {
        const dist = new Array(n).fill(Infinity);
        dist[source] = 0;
        const heap = [];
        heapPush(heap, [0, source]);
        while (heap.length > 0) {
            const [d, u] = heapPop(heap);
            if (d > dist[u]) continue;
            for (const [v, w] of adj[u]) {
                if (d + w < dist[v]) {
                    dist[v] = d + w;
                    heapPush(heap, [dist[v], v]);
                }
            }
        }
        return dist;
    };

    const fromStart = shortestFrom(0);
    const fromEnd = shortestFrom(n - 1);
    const best = fromStart[n - 1];
    const answer = new Array(edges.length).fill(false);
    if (best === Infinity) return answer;
    for (let i = 0; i < edges.length; i++) {
        const [a, b, w] = edges[i];
        const oneWay = fromStart[a] + w + fromEnd[b];
        const otherWay = fromStart[b] + w + fromEnd[a];
        answer[i] = oneWay === best || otherWay === best;
    }
    return answer;
}
