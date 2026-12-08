function maxRevenue(vacantSeats, fans) {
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
            while (true) {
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
    for (const seats of vacantSeats) {
        if (seats > 0) push(seats);
    }
    let total = 0;
    for (let i = 0; i < fans; i++) {
        const seats = pop();
        total += seats;
        if (seats > 1) push(seats - 1);
    }
    return total;
}
