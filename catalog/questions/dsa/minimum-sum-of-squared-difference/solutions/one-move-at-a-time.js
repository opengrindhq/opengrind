function minSumSquareDiff(nums1, nums2, k1, k2) {
    const heap = nums1.map((a, i) => Math.abs(a - nums2[i]));  // a max-heap: the largest gap is at the front
    const n = heap.length;
    // Move the gap at i down until neither gap under it is larger.
    const sink = (i) => {
        for (;;) {
            const left = 2 * i + 1;
            const right = left + 1;
            let big = i;
            if (left < n && heap[left] > heap[big]) big = left;
            if (right < n && heap[right] > heap[big]) big = right;
            if (big === i) return;
            [heap[i], heap[big]] = [heap[big], heap[i]];
            i = big;
        }
    };
    for (let i = (n >> 1) - 1; i >= 0; i--) sink(i);
    let moves = k1 + k2;
    while (moves > 0 && heap[0] > 0) {
        const top = heap[0];
        const smaller = top - 1;
        heap[0] = smaller;
        sink(0);
        moves--;
    }
    return heap.reduce((total, gap) => total + gap * gap, 0);
}
