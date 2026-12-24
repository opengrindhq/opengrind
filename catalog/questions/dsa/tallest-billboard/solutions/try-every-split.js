/**
 * @param {number[]} rods
 * @return {number}
 */
function tallestBillboard(rods) {
    const n = rods.length;
    let best = 0;
    // Each rod goes on neither post (0), on the first post (1) or on the second post (2).
    const choice = new Array(n).fill(0);
    while (true) {
        let first = 0, second = 0;
        for (let i = 0; i < n; i++) {
            if (choice[i] === 1) first += rods[i];
            if (choice[i] === 2) second += rods[i];
        }
        if (first === second) best = Math.max(best, first);
        // Move to the next way, as a counter does: the last rod changes fastest.
        let i = n - 1;
        while (i >= 0 && choice[i] === 2) choice[i--] = 0;
        if (i < 0) return best;
        choice[i]++;
    }
}
