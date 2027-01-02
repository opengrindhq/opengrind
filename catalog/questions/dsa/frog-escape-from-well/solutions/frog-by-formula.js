function frogJumps(depth, up, down) {
    if (depth <= up) return 1;
    const step = up - down;  // what one jump and slide gain
    const gap = depth - up;  // from here or higher, one jump gets out
    let cycles = Math.floor(gap / step);
    if (cycles * step < gap) cycles++;  // round up: a part of a cycle needs a whole one
    const jumps = cycles + 1;
    return jumps;
}
