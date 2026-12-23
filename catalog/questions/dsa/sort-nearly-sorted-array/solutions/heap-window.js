function sortNearlySorted(arr, k) {
    // A min-heap in an array: heap[0] is always the smallest.
    const heap = [];
    const push = (v) => {
        heap.push(v);
        let i = heap.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (heap[p] <= heap[i]) break;
            [heap[p], heap[i]] = [heap[i], heap[p]];
            i = p;
        }
    };
    const pop = () => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let m = i;
                if (l < heap.length && heap[l] < heap[m]) m = l;
                if (r < heap.length && heap[r] < heap[m]) m = r;
                if (m === i) break;
                [heap[m], heap[i]] = [heap[i], heap[m]];
                i = m;
            }
        }
        return top;
    };
    // Every value that could belong in slot 0.
    for (let i = 0; i <= k; i++) push(arr[i]);
    const out = [];
    for (let i = k + 1; i < arr.length; i++) {
        // arr[i] and everything after it is more than k places from the slot being filled.
        const smallest = pop();
        out.push(smallest);
        push(arr[i]); // now the next slot's candidates are all in
    }
    while (heap.length > 0) {
        const smallest = pop();
        out.push(smallest);
    }
    return out;
}
