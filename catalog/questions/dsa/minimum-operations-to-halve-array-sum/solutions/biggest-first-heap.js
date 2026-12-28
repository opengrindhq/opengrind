function halveArray(nums) {
    // A min-heap of negated values, so the top is the biggest number.
    const heap = nums.map((x) => -x);
    const n = heap.length;
    for (let i = (n >> 1) - 1; i >= 0; i--) siftDown(heap, i, n);
    let total = 0;
    for (const x of nums) total += x;
    const goal = total / 2;
    let removed = 0;
    let ops = 0;
    while (removed < goal) {
        const biggest = -heap[0];
        const half = biggest / 2;  // one half leaves the sum, the other goes back
        heap[0] = -half;
        siftDown(heap, 0, n);
        removed += half;
        ops++;
    }
    return ops;
}

function siftDown(heap, i, n) {
    while (true) {
        let smallest = i;
        const left = 2 * i + 1, right = left + 1;
        if (left < n && heap[left] < heap[smallest]) smallest = left;
        if (right < n && heap[right] < heap[smallest]) smallest = right;
        if (smallest === i) return;
        [heap[i], heap[smallest]] = [heap[smallest], heap[i]];
        i = smallest;
    }
}
