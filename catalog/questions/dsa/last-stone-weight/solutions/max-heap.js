function lastStoneWeight(stones) {
    // A max-heap stored in a plain array.
    const heap = [];
    const push = (v) => {
        heap.push(v);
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
                let biggest = i;
                if (left < heap.length && heap[left] > heap[biggest]) biggest = left;
                if (right < heap.length && heap[right] > heap[biggest]) biggest = right;
                if (biggest === i) break;
                [heap[biggest], heap[i]] = [heap[i], heap[biggest]];
                i = biggest;
            }
        }
        return top;
    };
    for (const s of stones) push(s);
    while (heap.length > 1) {
        const heavier = pop();
        const lighter = pop();
        const leftover = heavier - lighter;
        if (leftover > 0) push(leftover);
    }
    return heap.length > 0 ? heap[0] : 0;
}
