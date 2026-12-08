/**
 * @param {number[]} target
 * @return {boolean}
 */
function isPossible(target) {
    const heap = [];
    function push(value) {
        heap.push(value);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent] >= heap[i]) break;
            [heap[parent], heap[i]] = [heap[i], heap[parent]];
            i = parent;
        }
    }
    function pop() {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let i = 0;
            while (true) {
                const left = 2 * i + 1;
                const right = left + 1;
                let best = i;
                if (left < heap.length && heap[left] > heap[best]) best = left;
                if (right < heap.length && heap[right] > heap[best]) best = right;
                if (best === i) break;
                [heap[best], heap[i]] = [heap[i], heap[best]];
                i = best;
            }
        }
        return top;
    }
    if (target.length === 1) return target[0] === 1;
    let total = 0;
    for (const value of target) {
        push(value);
        total += value;
    }
    while (true) {
        const largest = pop();
        const rest = total - largest;
        if (largest === 1 || rest === 1) return true;
        if (largest <= rest || largest % rest === 0) return false;
        const remainder = largest % rest;
        total = rest + remainder;
        push(remainder);
    }
}
