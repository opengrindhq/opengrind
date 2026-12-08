function frogJumps(depth, up, down) {
    if (depth <= up) return 1;
    const step = up - down;
    const gap = depth - up;
    let cycles = Math.floor(gap / step);
    if (cycles * step < gap) cycles++;
    return cycles + 1;
}
