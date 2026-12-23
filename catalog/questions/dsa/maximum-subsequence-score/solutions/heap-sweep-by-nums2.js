function maxScore(nums1, nums2, k) {
    // A small min-heap of the nums1 values held so far.
    const heap = [];
    const push = (value) => {
        heap.push(value);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent] <= heap[i]) {
                break;
            }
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
                if (left < heap.length && heap[left] < heap[smallest]) {
                    smallest = left;
                }
                if (right < heap.length && heap[right] < heap[smallest]) {
                    smallest = right;
                }
                if (smallest === i) {
                    break;
                }
                [heap[i], heap[smallest]] = [heap[smallest], heap[i]];
                i = smallest;
            }
        }
        return top;
    };

    const order = nums1.map((_, i) => i).sort((a, b) => nums2[b] - nums2[a]);
    let total = 0;
    let best = 0;
    for (const i of order) {
        const limit = nums2[i];
        const value = nums1[i];
        push(value);
        total += value;
        if (heap.length > k) {
            // Keep only the k largest nums1 values seen so far.
            const dropped = pop();
            total -= dropped;
        }
        // Every value held has a nums2 value of at least the limit.
        const score = total * limit;
        if (heap.length === k) {
            best = Math.max(best, score);
        }
    }
    return best;
}
