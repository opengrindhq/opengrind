/**
 * @param {number[][]} arrays
 * @param {number} k
 * @return {number}
 */
function kthSmallest(arrays, k) {
    // Each entry is [value, array index, position in that array].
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
        const [v, ai, pos] = pop();
        value = v;
        if (pos + 1 < arrays[ai].length) push([arrays[ai][pos + 1], ai, pos + 1]);
    }
    return value;
}
