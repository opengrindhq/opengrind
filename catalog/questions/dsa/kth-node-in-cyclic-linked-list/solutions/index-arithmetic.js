function kthNode(values, cycleStart, steps) {
    const n = values.length;
    if (steps < n) return values[steps]; // the walk ends before it follows the link back
    const loopLength = n - cycleStart;
    const past = steps - cycleStart; // steps taken after reaching the loop
    const offset = past % loopLength; // whole laps change nothing
    const stop = cycleStart + offset;
    return values[stop];
}
