function minOperations(n) {
    let moves = 0;
    for (let i = 0; i < n; i++) {
        const box = 2 * i + 1;
        // Every box ends on n, so a box above n gives away its excess, one unit per move.
        const excess = Math.max(0, box - n);
        moves += excess;
    }
    return moves;
}
