function minOperations(s, letters, k) {
    const allowed = new Set(letters);
    let total = 0;
    for (let r = 0; r < k; r++) {
        const count = new Map();
        let size = 0;
        for (let i = r; i < s.length; i += k) {
            count.set(s[i], (count.get(s[i]) || 0) + 1);
            size++;
        }
        let best = 0;
        for (const c of allowed) best = Math.max(best, count.get(c) || 0);
        const changes = size - best;
        total += changes;
    }
    return total;
}
