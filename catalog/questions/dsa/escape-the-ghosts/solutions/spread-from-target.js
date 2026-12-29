function escapeGhosts(ghosts, target) {
    const key = (x, y) => `${x},${y}`;
    const starts = new Set(ghosts.map(([x, y]) => key(x, y)));
    let ring = [[target[0], target[1]]]; // the squares exactly `moves` moves from the target
    const seen = new Set([key(target[0], target[1])]);
    let moves = 0;
    while (true) {
        // Look for a ghost first: one on the same ring as you is as close as you are.
        for (const [x, y] of ring) {
            if (starts.has(key(x, y))) return false;
        }
        if (seen.has(key(0, 0))) return true;
        const nextRing = [];
        for (const [x, y] of ring) {
            for (const [a, b] of [[x + 1, y], [x - 1, y], [x, y + 1], [x, y - 1]]) {
                if (!seen.has(key(a, b))) {
                    seen.add(key(a, b));
                    nextRing.push([a, b]);
                }
            }
        }
        ring = nextRing;
        moves++;
    }
}
