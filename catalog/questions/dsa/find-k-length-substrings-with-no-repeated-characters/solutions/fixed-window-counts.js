function countDistinctKSubstrings(s, k) {
    const counts = new Map();
    let total = 0;
    for (let right = 0; right < s.length; right++) {
        const ch = s[right];
        counts.set(ch, (counts.get(ch) || 0) + 1);
        if (right >= k) {
            const out = s[right - k];
            const remaining = counts.get(out) - 1;
            if (remaining === 0) counts.delete(out);
            else counts.set(out, remaining);
        }
        if (right >= k - 1 && counts.size === k) total++;
    }
    return total;
}
