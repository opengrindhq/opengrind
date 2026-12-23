function countOccurrences(text, pattern) {
    const s = pattern + "#" + text;
    const n = s.length, m = pattern.length;
    const z = new Array(n).fill(0);
    let left = 0, right = 0;  // the box: the match found so far that reaches furthest right
    for (let i = 1; i < n; i++) {
        let known = 0;
        if (i < right) {
            const twin = i - left;  // the same place in the front of s
            const room = right - i;   // letters left in the box
            known = Math.min(room, z[twin]);
        }
        z[i] = known;
        while (i + z[i] < n && s[z[i]] === s[i + z[i]]) z[i]++;
        if (i + z[i] > right) { left = i; right = i + z[i]; }
    }
    let count = 0;
    for (let i = m + 1; i < n; i++) if (z[i] >= m) count++;
    return count;
}
