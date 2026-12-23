/**
 * @param {number[][]} points
 * @param {number} k
 * @return {number[][]}
 */
function kClosest(points, k) {
    // Max-heap of [squared distance, index]: the farthest kept point is on top.
    const heap = [];

    function push(item) {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent][0] >= heap[i][0]) {
                break;
            }
            [heap[parent], heap[i]] = [heap[i], heap[parent]];
            i = parent;
        }
    }

    function pop() {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let i = 0;
            for (;;) {
                const left = 2 * i + 1;
                const right = left + 1;
                let largest = i;
                if (left < heap.length && heap[left][0] > heap[largest][0]) {
                    largest = left;
                }
                if (right < heap.length && heap[right][0] > heap[largest][0]) {
                    largest = right;
                }
                if (largest === i) {
                    break;
                }
                [heap[largest], heap[i]] = [heap[i], heap[largest]];
                i = largest;
            }
        }
        return top;
    }

    for (let i = 0; i < points.length; i++) {
        const [x, y] = points[i];
        const d = x * x + y * y;
        push([d, i]);
        if (heap.length > k) {
            pop();
        }
    }
    return heap.map(([, i]) => points[i]);
}
