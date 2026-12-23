/**
 * @param {number[]} quality
 * @param {number[]} wage
 * @param {number} k
 * @return {number}
 */
function mincostToHireWorkers(quality, wage, k) {
    const n = quality.length;
    const rates = quality.map((q, i) => wage[i] / q);  // the least each worker takes per unit of quality
    const order = Array.from({ length: n }, (_, i) => i);
    order.sort((a, b) => rates[a] - rates[b]);

    // A max-heap of the qualities in the group, stored in an array.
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
                let largest = i;
                if (left < heap.length && heap[left] > heap[largest]) largest = left;
                if (right < heap.length && heap[right] > heap[largest]) largest = right;
                if (largest === i) break;
                [heap[largest], heap[i]] = [heap[i], heap[largest]];
                i = largest;
            }
        }
        return top;
    };

    let total = 0;
    let best = Infinity;
    for (const i of order) {
        const rate = rates[i];  // the highest rate so far, so everyone in the heap accepts it
        push(quality[i]);
        total += quality[i];
        if (heap.length > k) {
            const dropped = pop();
            total -= dropped;
        }
        if (heap.length === k) {
            const cost = rate * total;
            best = Math.min(best, cost);
        }
    }
    return best;
}
