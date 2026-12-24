function longestSubstring(s, k) {
    const counts = new Array(26).fill(0);
    for (const ch of s) counts[ch.charCodeAt(0) - 97]++;
    for (let i = 0; i < 26; i++) {
        if (counts[i] > 0 && counts[i] < k) {
            // No valid substring can contain this letter, so cut the string at every copy of it.
            const weak = String.fromCharCode(97 + i);
            let best = 0;
            for (const piece of s.split(weak)) {
                best = Math.max(best, longestSubstring(piece, k));
            }
            return best;
        }
    }
    return s.length;
}
