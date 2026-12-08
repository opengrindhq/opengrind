function longestSubstring(s, k) {
    const counts = new Array(26).fill(0);
    for (const ch of s) counts[ch.charCodeAt(0) - 97]++;
    for (let i = 0; i < 26; i++) {
        if (counts[i] > 0 && counts[i] < k) {
            const bad = String.fromCharCode(97 + i);
            return Math.max(...s.split(bad).map((piece) => longestSubstring(piece, k)));
        }
    }
    return s.length;
}
