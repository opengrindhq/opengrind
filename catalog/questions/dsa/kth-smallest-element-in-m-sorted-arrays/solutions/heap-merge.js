/**
 * @param {number[][]} arrays
 * @param {number} k
 * @return {number}
 */
function kthSmallest(arrays, k) {
    // The front of an array is its first value not taken yet: [value, array, position].
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let c = heap.length - 1;
        while (c > 0) {
            const p = (c - 1) >> 1;
            if (heap[p][0] <= heap[c][0]) break;
            [heap[p], heap[c]] = [heap[c], heap[p]];
            c = p;
        }
    };
    const pop = () => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let p = 0;
            for (;;) {
                const l = 2 * p + 1, r = l + 1;
                let s = p;
                if (l < heap.length && heap[l][0] < heap[s][0]) s = l;
                if (r < heap.length && heap[r][0] < heap[s][0]) s = r;
                if (s === p) break;
                [heap[p], heap[s]] = [heap[s], heap[p]];
                p = s;
            }
        }
        return top;
    };
    arrays.forEach((arr, i) => push([arr[0], i, 0]));
    let value = 0;
    for (let step = 0; step < k; step++) {
        const [taken, i, j] = pop();
        value = taken;
        if (j + 1 < arrays[i].length) {
            const following = arrays[i][j + 1];
            push([following, i, j + 1]);
        }
    }
    return value;
}
