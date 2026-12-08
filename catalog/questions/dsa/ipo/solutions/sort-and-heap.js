/**
 * @param {number} k
 * @param {number} w
 * @param {number[]} profits
 * @param {number[]} capital
 * @return {number}
 */
function findMaximizedCapital(k, w, profits, capital) {
    const n = profits.length;
    const order = Array.from({ length: n }, (_, i) => i).sort((a, b) => capital[a] - capital[b]);
    const heap = [];  // max-heap of profits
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
                const l = 2 * i + 1;
                const r = l + 1;
                let big = i;
                if (l < heap.length && heap[l] > heap[big]) big = l;
                if (r < heap.length && heap[r] > heap[big]) big = r;
                if (big === i) break;
                [heap[big], heap[i]] = [heap[i], heap[big]];
                i = big;
            }
        }
        return top;
    };
    let cash = w;
    let next = 0;
    for (let round = 0; round < k; round++) {
        while (next < n && capital[order[next]] <= cash) {
            push(profits[order[next]]);
            next++;
        }
        if (heap.length === 0) break;
        cash += pop();
    }
    return cash;
}
