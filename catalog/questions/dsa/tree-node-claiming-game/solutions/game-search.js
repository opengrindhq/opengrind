function canWin(n, edges, start) {
    const adj = new Array(n).fill(0); // bit b of adj[a] is on when a and b are joined
    for (const [a, b] of edges) {
        adj[a] |= 1 << b;
        adj[b] |= 1 << a;
    }
    const full = (1 << n) - 1;
    const memo = new Map();
    const bitCount = (x) => {
        let count = 0;
        while (x) {
            count += x & 1;
            x >>= 1;
        }
        return count;
    };

    // The first player's nodes minus the second player's at the end, when both play their best from here.
    function finalLead(mine, theirs, turn, passed) {
        const key = mine | (theirs << 10) | (turn << 20) | ((passed ? 1 : 0) << 21);
        if (memo.has(key)) return memo.get(key);
        const unclaimed = full & ~(mine | theirs);
        const own = turn === 0 ? mine : theirs;
        let reach = 0;
        for (let i = 0; i < n; i++) {
            if ((own >> i) & 1) reach |= adj[i];
        }
        const claims = reach & unclaimed;
        let lead;
        if (unclaimed === 0 || (claims === 0 && passed)) {
            const mineCount = bitCount(mine);
            const theirsCount = bitCount(theirs);
            lead = mineCount - theirsCount;
        } else if (claims === 0) {
            lead = finalLead(mine, theirs, 1 - turn, true);
        } else {
            const leads = [];
            for (let i = 0; i < n; i++) {
                if (((claims >> i) & 1) === 0) continue;
                if (turn === 0) leads.push(finalLead(mine | (1 << i), theirs, 1, false));
                else leads.push(finalLead(mine, theirs | (1 << i), 0, false));
            }
            lead = turn === 0 ? Math.max(...leads) : Math.min(...leads);
        }
        memo.set(key, lead);
        return lead;
    }

    const openings = []; // the final lead after each first claim
    for (let first = 0; first < n; first++) {
        if (first !== start) openings.push(finalLead(1 << first, 1 << start, 1, false));
    }
    const best = Math.max(...openings);
    return best > 0;
}
