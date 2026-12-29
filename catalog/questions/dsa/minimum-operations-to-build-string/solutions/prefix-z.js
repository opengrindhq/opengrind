function minOperations(s) {
    const n = s.length;
    // z[i]: how many letters, reading on from position i, agree with the front of s.
    const z = new Array(n).fill(0);
    if (n > 0) z[0] = n;
    let left = 0, right = 0;  // the box: the match found so far that reaches furthest right
    for (let i = 1; i < n; i++) {
        let known = 0;
        if (i < right) {
            const twin = i - left;   // the same place in the front of s
            const room = right - i;  // letters left in the box
            known = Math.min(room, z[twin]);
        }
        z[i] = known;
        while (i + z[i] < n && s[z[i]] === s[i + z[i]]) z[i]++;
        if (i + z[i] > right) {
            left = i;
            right = i + z[i];
        }
    }
    const best = new Array(n + 1).fill(0);  // best[k]: the fewest moves that build the first k letters
    for (let length = 1; length <= n; length++) {
        const appended = best[length - 1] + 1;
        best[length] = appended;
        const half = Math.floor(length / 2);
        const extra = length % 2;  // 1 when the length is odd
        if (extra === 0 && z[half] >= half) {
            const doubled = best[half] + 1;
            best[length] = Math.min(appended, doubled);
        }
    }
    return best[n];
}
