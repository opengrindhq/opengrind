function frogJumps(depth, up, down) {
    let height = 0;
    let jumps = 0;
    while (true) {
        jumps++;
        const top = height + up;
        if (top >= depth) return jumps;  // out: no slide after this jump
        height = top - down;
    }
}
