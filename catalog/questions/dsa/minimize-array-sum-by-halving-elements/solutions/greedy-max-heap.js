function minSumAfterHalving(nums, k) {
    // A max-heap stored in a plain array: the largest element is in front.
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
                const left = 2 * i + 1;
                const right = left + 1;
                let big = i;
                if (left < heap.length && heap[left] > heap[big]) big = left;
                if (right < heap.length && heap[right] > heap[big]) big = right;
                if (big === i) break;
                [heap[big], heap[i]] = [heap[i], heap[big]];
                i = big;
            }
        }
        return top;
    };
    for (const value of nums) push(value);
    for (let op = 0; op < k; op++) {
        const largest = heap[0];
        const half = Math.floor(largest / 2);
        const saved = largest - half; // what this halving takes off the sum
        if (saved === 0) break; // every element is 0
        pop();
        push(half);
    }
    return heap.reduce((sum, value) => sum + value, 0);
}
