function maximumProduct(nums, k) {
    const MOD = 1000000007;
    const heap = [...nums];
    const n = heap.length;
    for (let i = (n >> 1) - 1; i >= 0; i--) siftDown(heap, i, n);
    for (let step = 0; step < k; step++) {
        heap[0] += 1;
        siftDown(heap, 0, n);
    }
    let product = 1;
    for (const x of heap) product = (product * x) % MOD;
    return product;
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
