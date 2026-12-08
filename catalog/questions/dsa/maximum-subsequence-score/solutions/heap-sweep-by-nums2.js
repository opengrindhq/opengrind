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
        push(nums1[i]);
        total += nums1[i];
        if (heap.length > k) {
            // Keep only the k largest nums1 values seen so far.
            total -= pop();
        }
        if (heap.length === k) {
            // nums2[i] is the smallest nums2 value in play, so it limits the score.
            best = Math.max(best, total * nums2[i]);
        }
    }
    return best;
}
