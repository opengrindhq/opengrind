function kthNode(values, cycleStart, steps) {
    const n = values.length;
    const loopLength = n - cycleStart;
    let stop = steps;
    while (stop >= n) {
        stop -= loopLength; // one lap less ends on the same node
    }
    return values[stop];
}
