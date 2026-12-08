function longestSubstringAtMostK(s, k) {
    const counts = new Map();
    let left = 0, best = 0;
    for (let right = 0; right < s.length; right++) {
        counts.set(s[right], (counts.get(s[right]) || 0) + 1);
        while (counts.size > k) {
            const out = s[left];
            counts.set(out, counts.get(out) - 1);
            if (counts.get(out) === 0) counts.delete(out);
            left++;
        }
        best = Math.max(best, right - left + 1);
    }
    return best;
}
