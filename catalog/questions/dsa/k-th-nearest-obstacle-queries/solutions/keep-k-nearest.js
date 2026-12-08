/**
 * @param {number[][]} queries
 * @param {number} k
 * @return {number[]}
 */
function resultsArray(queries, k) {
    // A max-heap of the k smallest distances seen so far; its top is the k-th nearest once full.
    const heap = [];
    const push = (value) => {
        heap.push(value);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent] >= heap[i]) break;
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
                let largest = i;
                if (left < heap.length && heap[left] > heap[largest]) largest = left;
                if (right < heap.length && heap[right] > heap[largest]) largest = right;
                if (largest === i) break;
                [heap[largest], heap[i]] = [heap[i], heap[largest]];
                i = largest;
            }
        }
        return top;
    };
    const out = [];
    for (const [x, y] of queries) {
        push(Math.abs(x) + Math.abs(y));
        if (heap.length > k) pop();
        out.push(heap.length === k ? heap[0] : -1);
    }
    return out;
}
