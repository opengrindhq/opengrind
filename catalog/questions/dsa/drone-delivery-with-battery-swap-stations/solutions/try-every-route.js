function fewestMoves(grid, battery, vouchers) {
    const rows = grid.length, cols = grid[0].length;
    const ways = [["up", -1, 0], ["left", 0, -1], ["down", 1, 0], ["right", 0, 1]];

    // The fewest moves from here to the customer, or -1 if no route gets there.
    function fly(r, c, charge, spare) {
        if (r === rows - 1 && c === cols - 1) return 0;
        let best = -1;
        if (charge === 0) return best;
        for (const [way, dr, dc] of ways) {
            const nr = r + dr, nc = c + dc;
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] === 1) continue;
            const options = [["land", charge - 1, spare]];
            if (grid[nr][nc] === 2 && spare > 0) options.push(["swap", battery, spare - 1]);
            for (const [act, nextCharge, nextSpare] of options) {
                const rest = fly(nr, nc, nextCharge, nextSpare);
                if (rest >= 0 && (best < 0 || rest + 1 < best)) best = rest + 1;
            }
        }
        return best;
    }

    const fewest = fly(0, 0, battery, vouchers);
    return fewest;
}
