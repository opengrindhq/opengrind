function findMinMoves(machines) {
    const n = machines.length;
    const total = machines.reduce((a, b) => a + b, 0);
    if (total % n !== 0) return -1;
    const share = total / n;
    let best = 0, flow = 0;
    for (const count of machines) {
        const surplus = count - share; // what this machine must lose; negative when it needs dresses
        // Net dresses that must cross the gap to the right of this machine; negative means leftward.
        flow += surplus;
        const crossing = Math.abs(flow);
        best = Math.max(best, crossing, surplus);
    }
    return best;
}
