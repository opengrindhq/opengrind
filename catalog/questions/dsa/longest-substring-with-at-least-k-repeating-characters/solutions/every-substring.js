function longestSubstring(s, k) {
    let best = 0;
    for (let start = 0; start < s.length; start++) {
        const counts = {};
        let longest = 0; // the longest valid substring that begins at start
        for (let end = start; end < s.length; end++) {
            const ch = s[end];
            counts[ch] = (counts[ch] || 0) + 1;
            if (Math.min(...Object.values(counts)) >= k) longest = end - start + 1;
        }
        best = Math.max(best, longest);
    }
    return best;
}
