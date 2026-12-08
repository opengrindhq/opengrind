function minAnagramLength(s) {
    const n = s.length;
    const total = new Array(26).fill(0);
    for (let i = 0; i < n; i++) total[s.charCodeAt(i) - 97]++;
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    // Every piece holds the same letters, so the piece count divides each letter's total.
    let g = 0;
    for (const c of total) g = gcd(g, c);
    // Try the most pieces first: that gives the shortest t, and the first match is the answer.
    for (let pieces = g; pieces >= 1; pieces--) {
        if (g % pieces !== 0) continue;
        const length = n / pieces;
        const first = new Array(26).fill(0);
        for (let i = 0; i < length; i++) first[s.charCodeAt(i) - 97]++;
        let ok = true;
        for (let start = length; start < n && ok; start += length) {
            const cur = new Array(26).fill(0);
            for (let i = start; i < start + length; i++) cur[s.charCodeAt(i) - 97]++;
            ok = cur.every((v, k) => v === first[k]);
        }
        if (ok) return length;
    }
    return n;
}
