/**
 * @param {number[][]} matrix
 * @param {number} k
 * @return {number}
 */
function kthSmallest(matrix, k) {
    const n = matrix.length;
    // A small binary min-heap of [value, r, c] entries.
    const heap = [];
    const push = (entry) => {
        heap.push(entry);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent][0] <= heap[i][0]) break;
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
            for (;;) {
                const left = 2 * i + 1;
                const right = left + 1;
                let least = i;
                if (left < heap.length && heap[left][0] < heap[least][0]) least = left;
                if (right < heap.length && heap[right][0] < heap[least][0]) least = right;
                if (least === i) break;
                [heap[i], heap[least]] = [heap[least], heap[i]];
                i = least;
            }
        }
        return top;
    };
    // The front of a row is its first cell not taken yet. Only the fronts are kept.
    for (let r = 0; r < n; r++) {
        push([matrix[r][0], r, 0]);
    }
    let value = 0;
    for (let taken = 0; taken < k; taken++) {
        const [top, r, c] = pop();
        value = top;
        if (c + 1 < n) {
            const following = matrix[r][c + 1];
            push([following, r, c + 1]);
        }
    }
    return value;
}
