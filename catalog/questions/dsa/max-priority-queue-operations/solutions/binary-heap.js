function maxPriorityQueuePops(kinds, values) {
    const heap = [];
    const out = [];
    for (let op = 0; op < kinds.length; op++) {
        if (kinds[op] === 1) {
            heap.push(values[op]);
            let i = heap.length - 1;
            while (i > 0) {
                const parent = (i - 1) >> 1;
                if (heap[parent] >= heap[i]) break;
                [heap[parent], heap[i]] = [heap[i], heap[parent]];
                i = parent;
            }
        } else if (heap.length === 0) {
            out.push(-1);
        } else {
            out.push(heap[0]);
            const last = heap.pop();
            if (heap.length > 0) {
                heap[0] = last;
                let i = 0;
                const n = heap.length;
                while (true) {
                    const left = 2 * i + 1;
                    const right = left + 1;
                    let big = i;
                    if (left < n && heap[left] > heap[big]) big = left;
                    if (right < n && heap[right] > heap[big]) big = right;
                    if (big === i) break;
                    [heap[i], heap[big]] = [heap[big], heap[i]];
                    i = big;
                }
            }
        }
    }
    return out;
}
