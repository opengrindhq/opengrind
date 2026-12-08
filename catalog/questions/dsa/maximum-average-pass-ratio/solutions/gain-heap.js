/**
 * @param {number[][]} classes
 * @param {number} extraStudents
 * @return {number}
 */
function maxAverageRatio(classes, extraStudents) {
    const gain = (p, t) => (p + 1) / (t + 1) - p / t;
    // Binary max-heap of {g, p, t} entries, largest gain at index 0.
    const heap = [];
    const siftUp = (i) => {
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent].g >= heap[i].g) break;
            [heap[parent], heap[i]] = [heap[i], heap[parent]];
            i = parent;
        }
    };
    const siftDown = (i) => {
        for (;;) {
            let best = i;
            const left = 2 * i + 1;
            const right = left + 1;
            if (left < heap.length && heap[left].g > heap[best].g) best = left;
            if (right < heap.length && heap[right].g > heap[best].g) best = right;
            if (best === i) break;
            [heap[best], heap[i]] = [heap[i], heap[best]];
            i = best;
        }
    };
    for (const [p, t] of classes) {
        heap.push({ g: gain(p, t), p, t });
        siftUp(heap.length - 1);
    }
    for (let k = 0; k < extraStudents; k++) {
        const p = heap[0].p + 1;
        const t = heap[0].t + 1;
        heap[0] = { g: gain(p, t), p, t };
        siftDown(0);
    }
    let total = 0;
    for (const e of heap) total += e.p / e.t;
    return total / classes.length;
}
