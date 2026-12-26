/**
 * @param {number[][]} mat
 * @return {number[]}
 */
function sortMatrix(mat) {
    const n = mat.length;
    // The front of a row is its first value not taken yet. Only the fronts are kept.
    const heap = [];
    const less = (a, b) => a[0] < b[0];
    const push = (item) => {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (!less(heap[i], heap[parent])) break;
            [heap[i], heap[parent]] = [heap[parent], heap[i]];
            i = parent;
        }
    };
    const pop = () => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let i = 0;
            while (true) {
                const left = 2 * i + 1;
                const right = left + 1;
                let smallest = i;
                if (left < heap.length && less(heap[left], heap[smallest])) smallest = left;
                if (right < heap.length && less(heap[right], heap[smallest])) smallest = right;
                if (smallest === i) break;
                [heap[i], heap[smallest]] = [heap[smallest], heap[i]];
                i = smallest;
            }
        }
        return top;
    };
    for (let r = 0; r < n; r++) push([mat[r][0], r, 0]);
    const result = [];
    while (heap.length > 0) {
        const [value, r, c] = pop();
        result.push(value);
        if (c + 1 < n) {
            const following = mat[r][c + 1];
            push([following, r, c + 1]);
        }
    }
    return result;
}
