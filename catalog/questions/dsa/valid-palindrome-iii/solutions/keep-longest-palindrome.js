function isKPalindrome(s, k) {
    const n = s.length;
    // nextRow[j]: the most letters we can keep from the piece s[i + 1..j]. An empty piece keeps 0.
    let nextRow = new Array(n).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        const first = s[i];
        const cur = new Array(n).fill(0);
        cur[i] = 1;
        for (let j = i + 1; j < n; j++) {
            const last = s[j];
            const inside = nextRow[j - 1], below = nextRow[j], left = cur[j - 1];
            if (first === last) {
                // Keep both ends around the best of the piece between them.
                cur[j] = inside + 2;
            } else {
                // Both ends can't stay: drop the first (below) or the last (left).
                cur[j] = Math.max(below, left);
            }
        }
        nextRow = cur;
    }
    const kept = nextRow[n - 1];
    const removed = n - kept;
    return removed <= k;
}
