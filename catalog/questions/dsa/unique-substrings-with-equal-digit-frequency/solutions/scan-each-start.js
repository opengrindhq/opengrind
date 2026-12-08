function countEqualFreqSubstrings(s) {
    const seen = new Set();
    const n = s.length;
    for (let i = 0; i < n; i++) {
        const counts = new Array(10).fill(0);
        for (let j = i; j < n; j++) {
            counts[s.charCodeAt(j) - 48]++;
            let common = 0;
            let balanced = true;
            for (const c of counts) {
                if (c === 0) continue;
                if (common === 0) common = c;
                else if (c !== common) { balanced = false; break; }
            }
            if (balanced) seen.add(s.slice(i, j + 1));
        }
    }
    return seen.size;
}
