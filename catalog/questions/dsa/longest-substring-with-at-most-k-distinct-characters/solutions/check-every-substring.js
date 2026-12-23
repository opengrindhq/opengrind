function longestSubstringAtMostK(s, k) {
    let best = 0;
    for (let start = 0; start < s.length; start++) {
        let fits = 0;
        for (let end = start; end < s.length; end++) {
            const length = end - start + 1;
            const distinct = new Set(s.slice(start, end + 1)).size;
            if (distinct <= k) fits = length;
        }
        best = Math.max(best, fits);
    }
    return best;
}
