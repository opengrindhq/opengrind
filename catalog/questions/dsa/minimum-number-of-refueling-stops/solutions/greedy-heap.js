function minRefuelStops(target, startFuel, stations) {
    // A max-heap of the fuel at the stations passed and not taken yet.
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
                const left = 2 * i + 1;
                const right = left + 1;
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

    let reach = startFuel;
    let stops = 0;
    for (const [pos, amount] of stations.concat([[target, 0]])) {
        while (reach < pos) {
            if (heap.length === 0) return -1;
            reach += pop();
            stops++;
        }
        push(amount);
    }
    return stops;
}
