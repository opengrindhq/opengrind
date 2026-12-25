function huffmanCodes(freqs) {
    const n = freqs.length;
    const heap = [];
    const less = (a, b) => a[0] < b[0] || (a[0] === b[0] && a[1] < b[1]);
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
            for (;;) {
                const l = 2 * i + 1;
                const r = l + 1;
                let m = i;
                if (l < heap.length && less(heap[l], heap[m])) m = l;
                if (r < heap.length && less(heap[r], heap[m])) m = r;
                if (m === i) break;
                [heap[i], heap[m]] = [heap[m], heap[i]];
                i = m;
            }
        }
        return top;
    };
    for (let i = 0; i < n; i++) push([freqs[i], i]);  // one piece per symbol
    const left = new Array(2 * n);
    const right = new Array(2 * n);
    let nextId = n;  // ids below n are symbols, the rest are joins
    while (heap.length > 1) {
        const [weightA, a] = pop();
        const [weightB, b] = pop();
        const joined = weightA + weightB;
        left[nextId] = a;
        right[nextId] = b;
        push([joined, nextId]);
        nextId++;
    }
    const codes = new Array(n);
    const stack = [[nextId - 1, '']];  // the last join is the root
    while (stack.length > 0) {
        const [node, path] = stack.pop();
        if (node < n) {
            codes[node] = path;
        } else {
            stack.push([left[node], path + '0']);
            stack.push([right[node], path + '1']);
        }
    }
    return codes;
}
