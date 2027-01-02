function maxConsecutiveOnes(s, k) {
    const n = s.length;
    let best = 0;
    for (let start = 0; start + k <= n; start++) {
        const edited = s.slice(0, start) + '1'.repeat(k) + s.slice(start + k);
        let longest = 0, ones = 0;
        for (const c of edited) {
            ones = c === '1' ? ones + 1 : 0;
            longest = Math.max(longest, ones);
        }
        best = Math.max(best, longest);
    }
    return best;
}
