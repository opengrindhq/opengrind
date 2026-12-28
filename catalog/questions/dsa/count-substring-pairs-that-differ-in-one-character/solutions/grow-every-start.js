function countSubstrings(s, t) {
    const n = s.length, m = t.length;
    let total = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < m; j++) {
            let differ = 0;  // positions that differ so far, walking right from s[i] and t[j]
            let pairs = 0;   // pairs that start here and differ in exactly one position
            for (let k = 0; k < Math.min(n - i, m - j); k++) {
                const a = i + k, b = j + k;  // the two positions compared now
                if (s[a] !== t[b]) differ++;
                if (differ === 2) break;
                if (differ === 1) pairs++;
            }
            total += pairs;
        }
    }
    return total;
}
