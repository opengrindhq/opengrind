function kthNode(values, cycleStart, steps) {
    const n = values.length;
    if (steps < n) return values[steps];
    return values[cycleStart + (steps - cycleStart) % (n - cycleStart)];
}
