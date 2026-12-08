/**
 * @param {number} n
 * @param {number} m
 * @return {number}
 */
function minOperations(n, m) {
    const digits = String(n).length;
    let size = 1;
    for (let i = 0; i < digits; i++) size *= 10;
    const prime = new Array(size).fill(true);
    prime[0] = false;
    prime[1] = false;
    for (let p = 2; p * p < size; p++) {
        if (prime[p]) {
            for (let q = p * p; q < size; q += p) prime[q] = false;
        }
    }
    if (prime[n] || prime[m]) return -1;

    // A binary min-heap of [cost, value] pairs, ordered by cost.
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent][0] <= heap[i][0]) break;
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
                let smallest = i;
                if (left < heap.length && heap[left][0] < heap[smallest][0]) smallest = left;
                if (right < heap.length && heap[right][0] < heap[smallest][0]) smallest = right;
                if (smallest === i) break;
                [heap[smallest], heap[i]] = [heap[i], heap[smallest]];
                i = smallest;
            }
        }
        return top;
    };

    const best = new Array(size).fill(Infinity);
    best[n] = n;
    push([n, n]);
    while (heap.length > 0) {
        const [cost, value] = pop();
        if (value === m) return cost;
        if (cost > best[value]) continue;
        let unit = 1;
        for (let place = 0; place < digits; place++) {
            const digit = Math.floor(value / unit) % 10;
            for (const step of [1, -1]) {
                if (digit + step < 0 || digit + step > 9) continue;
                const next = value + step * unit;
                if (prime[next]) continue;
                if (cost + next < best[next]) {
                    best[next] = cost + next;
                    push([cost + next, next]);
                }
            }
            unit *= 10;
        }
    }
    return -1;
}
