/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} multiplier
 * @return {number[]}
 */
function getFinalState(nums, k, multiplier) {
    const heap = [];  // pairs compare by number, then by index

    function push(item) {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (heap[p][0] < heap[i][0] || (heap[p][0] === heap[i][0] && heap[p][1] <= heap[i][1])) {
                break;
            }
            const tmp = heap[p];
            heap[p] = heap[i];
            heap[i] = tmp;
            i = p;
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
                const right = 2 * i + 2;
                let best = i;
                if (left < heap.length && (heap[left][0] < heap[best][0] || (heap[left][0] === heap[best][0] && heap[left][1] < heap[best][1]))) {
                    best = left;
                }
                if (right < heap.length && (heap[right][0] < heap[best][0] || (heap[right][0] === heap[best][0] && heap[right][1] < heap[best][1]))) {
                    best = right;
                }
                if (best === i) break;
                const tmp = heap[best];
                heap[best] = heap[i];
                heap[i] = tmp;
                i = best;
            }
        }
        return top;
    }

    for (let i = 0; i < nums.length; i++) {
        push([nums[i], i]);
    }
    for (let op = 0; op < k; op++) {
        const [val, idx] = pop();
        const grown = val * multiplier;
        push([grown, idx]);
    }
    const res = new Array(nums.length);
    while (heap.length > 0) {
        const [val, idx] = pop();
        res[idx] = val;
    }
    return res;
}
