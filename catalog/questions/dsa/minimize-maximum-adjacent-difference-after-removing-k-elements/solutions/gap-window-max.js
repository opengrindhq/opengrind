function minMaxGap(values, k) {
    const n = values.length;
    const width = n - k - 1; // the n - k values kept have this many gaps between them
    const gaps = [];
    for (let i = 0; i + 1 < n; i++) gaps.push(values[i + 1] - values[i]);
    const waiting = []; // positions of gaps that can still be a largest, decreasing from head to the end
    let head = 0; // the front of waiting; moving it on is cheaper than shifting the array
    let best = Infinity;
    for (let i = 0; i < gaps.length; i++) {
        const gap = gaps[i];
        const start = Math.max(0, i - width + 1); // the window is start..i
        while (waiting.length > head && gaps[waiting[waiting.length - 1]] <= gap) waiting.pop(); // beaten
        waiting.push(i);
        if (waiting[head] < start) head++; // it has left the window
        if (i >= width - 1) {
            const front = waiting[head];
            const largest = gaps[front];
            best = Math.min(best, largest);
        }
    }
    return best;
}
