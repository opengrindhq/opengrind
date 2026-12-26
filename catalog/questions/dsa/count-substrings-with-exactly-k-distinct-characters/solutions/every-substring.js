function countKDistinct(s, k) {
    let total = 0;
    for (let start = 0; start < s.length; start++) {
        const seen = new Set();
        let found = 0; // substrings from this start with exactly k different letters
        for (let end = start; end < s.length; end++) {
            seen.add(s[end]);
            if (seen.size > k) break; // every longer one holds these letters too
            if (seen.size === k) found++;
        }
        total += found;
    }
    return total;
}
