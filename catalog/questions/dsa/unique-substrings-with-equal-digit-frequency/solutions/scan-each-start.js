function countEqualFreqSubstrings(s) {
    const seen = new Set();
    const n = s.length;
    for (let start = 0; start < n; start++) {
        const counts = new Array(10).fill(0);
        for (let end = start; end < n; end++) {
            const digit = s.charCodeAt(end) - 48;
            counts[digit]++;
            let common = 0;  // the count of the first digit present
            let balanced = true;
            for (const c of counts) {
                if (c === 0) continue;  // digits not in the substring don't matter
                if (common === 0) common = c;
                else if (c !== common) { balanced = false; break; }
            }
            if (balanced) {
                const substring = s.slice(start, end + 1);
                seen.add(substring);
            }
        }
    }
    return seen.size;
}
