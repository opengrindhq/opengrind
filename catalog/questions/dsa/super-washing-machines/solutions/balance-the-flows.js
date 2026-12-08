function findMinMoves(machines) {
    const n = machines.length;
    const total = machines.reduce((a, b) => a + b, 0);
    if (total % n !== 0) return -1;
    const average = total / n;
    let best = 0, flow = 0;
    for (const count of machines) {
        const surplus = count - average;
        // Net dresses that must cross the gap to the right of this machine.
        flow += surplus;
        best = Math.max(best, Math.abs(flow), surplus);
    }
    return best;
}
