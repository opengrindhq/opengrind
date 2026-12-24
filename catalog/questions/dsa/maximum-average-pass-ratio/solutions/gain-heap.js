/**
 * @param {number[][]} classes
 * @param {number} extraStudents
 * @return {number}
 */
function maxAverageRatio(classes, extraStudents) {
    // How much a class's ratio rises if one more student joins and passes.
    const gain = (p, t) => (p + 1) / (t + 1) - p / t;
    const n = classes.length;
    const passes = classes.map((c) => c[0]);
    const totals = classes.map((c) => c[1]);
    const gains = classes.map(([p, t]) => gain(p, t));
    const heap = classes.map((_, i) => i); // a max-heap of classes by gain, largest at index 0
    const siftDown = (at) => {
        for (;;) {
            let largest = at;
            const left = 2 * at + 1;
            const right = left + 1;
            if (left < n && gains[heap[left]] > gains[heap[largest]]) largest = left;
            if (right < n && gains[heap[right]] > gains[heap[largest]]) largest = right;
            if (largest === at) return;
            [heap[largest], heap[at]] = [heap[at], heap[largest]];
            at = largest;
        }
    };
    for (let at = (n >> 1) - 1; at >= 0; at--) siftDown(at);
    for (let k = 0; k < extraStudents; k++) {
        const i = heap[0]; // the class with the largest gain
        passes[i]++;
        totals[i]++;
        gains[i] = gain(passes[i], totals[i]); // the only gain that changed
        siftDown(0);
    }
    let average = 0;
    for (let i = 0; i < n; i++) average += passes[i] / totals[i] / n;
    return average;
}
