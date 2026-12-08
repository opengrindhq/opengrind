function minSumAfterHalving(nums, k) {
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
    for (let i = 0; i < k && heap[0] > 0; i++) {
        const largest = pop();
        push(Math.floor(largest / 2));
    }
    return heap.reduce((sum, value) => sum + value, 0);
}
