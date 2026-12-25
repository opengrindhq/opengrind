function wonderfulSubstrings(word) {
    let count = 0;
    const n = word.length;
    for (let start = 0; start < n; start++) {
        let odd = 0; // one bit per letter: 1 when its count in the substring is odd
        for (let end = start; end < n; end++) {
            odd ^= 1 << (word.charCodeAt(end) - 97);
            // Removing the lowest 1 leaves nothing when at most one letter is odd.
            if ((odd & (odd - 1)) === 0) {
                count++;
            }
        }
    }
    return count;
}
