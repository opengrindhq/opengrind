/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumPairRemoval(nums) {
    const n = nums.length;
    const values = nums.slice();
    const prev = new Array(n);
    const next = new Array(n);
    const alive = new Array(n).fill(true);
    for (let i = 0; i < n; i++) {
        prev[i] = i - 1;
        next[i] = i + 1 < n ? i + 1 : -1;
    }

    // A binary min-heap of [sum, left index]: smallest sum first, then the leftmost pair.
    const heap = [];
    const less = (a, b) => a[0] < b[0] || (a[0] === b[0] && a[1] < b[1]);
    const push = (item) => {
        heap.push(item);
        let k = heap.length - 1;
        while (k > 0) {
            const parent = (k - 1) >> 1;
            if (!less(heap[k], heap[parent])) break;
            [heap[k], heap[parent]] = [heap[parent], heap[k]];
            k = parent;
        }
    };
    const pop = () => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let k = 0;
            for (;;) {
                const left = 2 * k + 1;
                const right = left + 1;
                let m = k;
                if (left < heap.length && less(heap[left], heap[m])) m = left;
                if (right < heap.length && less(heap[right], heap[m])) m = right;
                if (m === k) break;
                [heap[k], heap[m]] = [heap[m], heap[k]];
                k = m;
            }
        }
        return top;
    };

    let bad = 0;
    for (let i = 0; i + 1 < n; i++) {
        if (values[i] > values[i + 1]) bad++;
        push([values[i] + values[i + 1], i]);
    }

    let operations = 0;
    while (bad > 0) {
        const [total, i] = pop();
        const j = next[i];
        if (!alive[i] || j === -1 || values[i] + values[j] !== total) continue;
        const p = prev[i];
        const q = next[j];
        if (p !== -1 && values[p] > values[i]) bad--;
        if (values[i] > values[j]) bad--;
        if (q !== -1 && values[j] > values[q]) bad--;
        values[i] = total;
        alive[j] = false;
        next[i] = q;
        if (q !== -1) prev[q] = i;
        if (p !== -1 && values[p] > values[i]) bad++;
        if (q !== -1 && values[i] > values[q]) bad++;
        if (p !== -1) push([values[p] + values[i], p]);
        if (q !== -1) push([values[i] + values[q], i]);
        operations++;
    }
    return operations;
}
