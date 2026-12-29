function countPaths(w, h, a, b) {
    const mod = 1000000007;

    // Of the paths from (x, y) to the end: how many there are, and how many visit (a, b).
    function walk(x, y, seen) {
        seen = seen || (x === a && y === b);
        if (x === w - 1) {
            const ended = y === 0 ? 1 : 0;  // only row 0 is the end
            return [ended, seen ? ended : 0];
        }
        let total = 0;
        let through = 0;
        for (let step = -1; step <= 1; step++) {
            const nextY = y + step;
            if (nextY >= 0 && nextY < h) {
                const found = walk(x + 1, nextY, seen);
                total += found[0];
                through += found[1];
            }
        }
        return [total % mod, through % mod];
    }

    const answer = walk(0, 0, false);
    return answer;
}
