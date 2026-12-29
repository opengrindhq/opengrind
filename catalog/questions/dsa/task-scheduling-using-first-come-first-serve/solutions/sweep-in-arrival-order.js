function completionTimes(starts, durations) {
    const n = starts.length;
    const order = starts.map((_, i) => i);
    order.sort((a, b) => starts[a] - starts[b] || a - b);
    const finish = new Array(n).fill(0);
    let freeAt = 0;  // when the processor can take another task
    for (const i of order) {
        const begin = Math.max(freeAt, starts[i]);  // wait for the processor, or for the task to arrive
        freeAt = begin + durations[i];
        finish[i] = freeAt;
    }
    return finish;
}
