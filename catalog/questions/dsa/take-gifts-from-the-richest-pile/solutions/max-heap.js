function pickGifts(gifts, k) {
    const heap = [...gifts];
    const siftDown = (start) => {
        let i = start;
        for (;;) {
            let largest = i;
            const left = 2 * i + 1;
            const right = left + 1;
            if (left < heap.length && heap[left] > heap[largest]) largest = left;
            if (right < heap.length && heap[right] > heap[largest]) largest = right;
            if (largest === i) return;
            [heap[i], heap[largest]] = [heap[largest], heap[i]];
            i = largest;
        }
    };
    for (let i = (heap.length >> 1) - 1; i >= 0; i--) siftDown(i);  // the biggest pile is now heap[0]
    for (let second = 0; second < k; second++) {
        const before = heap[0];
        const after = Math.floor(Math.sqrt(before));
        heap[0] = after;
        siftDown(0);
    }
    const total = heap.reduce((a, b) => a + b, 0);
    return total;
}
