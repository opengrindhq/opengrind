function minOperations(s, letters, k) {
    let total = 0;
    for (let r = 0; r < k; r++) {
        const group = [];
        for (let i = r; i < s.length; i += k) group.push(s[i]);
        let best = group.length;
        for (const c of letters) {
            let changes = 0;
            for (const x of group) {
                if (x !== c) changes++;
            }
            best = Math.min(best, changes);
        }
        total += best;
    }
    return total;
}
