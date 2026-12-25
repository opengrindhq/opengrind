function canBeValid(s, locked) {
    let reachable = new Set([0]);  // the open counts some choice can leave
    for (let i = 0; i < s.length; i++) {
        let steps;
        if (locked[i] === "1") steps = [s[i] === "(" ? 1 : -1];
        else steps = [1, -1];
        const next = new Set();
        for (const b of reachable)
            for (const d of steps)
                if (b + d >= 0) next.add(b + d);
        reachable = next;
        if (reachable.size === 0) return false;
    }
    return reachable.has(0);
}
