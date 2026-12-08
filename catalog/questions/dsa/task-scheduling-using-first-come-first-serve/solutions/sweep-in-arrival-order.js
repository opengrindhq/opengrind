function completionTimes(starts, durations) {
    const n = starts.length;
    const order = starts.map((_, i) => i);
    order.sort((a, b) => starts[a] - starts[b] || a - b);
    const finish = new Array(n).fill(0);
    let freeAt = 0;
    for (const i of order) {
        freeAt = Math.max(freeAt, starts[i]) + durations[i];
        finish[i] = freeAt;
    }
    return finish;
}
