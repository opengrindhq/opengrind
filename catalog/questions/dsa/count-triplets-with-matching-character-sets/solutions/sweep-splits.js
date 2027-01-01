function groupRightPieces(s) {
    const n = s.length;
    // rightGroups[m]: for right pieces starting at m, each set of letters with the first end that
    // gives it and how many ends give it.
    const rightGroups = new Array(n);
    const first = new Array(26).fill(-1); // each letter's nearest position at or after m
    for (let m = n - 1; m >= 1; m--) {
        first[s.charCodeAt(m) - 97] = m;
        const positions = first.filter((p) => p >= 0).sort((a, b) => a - b);
        rightGroups[m] = new Map();
        let mask = 0;
        for (let t = 0; t < positions.length; t++) {
            const pos = positions[t];
            mask |= 1 << (s.charCodeAt(pos) - 97);
            const after = t + 1 < positions.length ? positions[t + 1] : n;
            const size = after - pos;
            rightGroups[m].set(mask, [pos, size]);
        }
    }
    return rightGroups;
}

function countMatchingTriplets(s) {
    const n = s.length;
    const rightGroups = groupRightPieces(s);
    let total = 0;
    const last = new Array(26).fill(-1); // each letter's nearest position before m
    for (let m = 1; m < n; m++) {
        last[s.charCodeAt(m - 1) - 97] = m - 1;
        const positions = last.filter((p) => p >= 0).sort((a, b) => b - a);
        let mask = 0;
        for (let t = 0; t < positions.length; t++) {
            const pos = positions[t];
            mask |= 1 << (s.charCodeAt(pos) - 97);
            const before = t + 1 < positions.length ? positions[t + 1] : -1;
            const starts = pos - before;
            const [, ends] = rightGroups[m].get(mask) || [m, 0];
            const triples = starts * ends;
            total += triples;
        }
    }
    return total;
}
