/**
 * @param {string} s
 * @return {number}
 */
function longestPalindromeLength(s) {
    const firstSeen = new Array(1024).fill(-1); // after how many digits each set of odd digits first came up
    firstSeen[0] = 0;
    let mask = 0; // one bit per digit: 1 when its count so far is odd
    let best = 0;
    for (let end = 1; end <= s.length; end++) {
        mask ^= 1 << (s.charCodeAt(end - 1) - 48);
        let start = end;
        for (let flip = -1; flip < 10; flip++) {
            const candidate = flip < 0 ? mask : mask ^ (1 << flip);
            if (firstSeen[candidate] >= 0) start = Math.min(start, firstSeen[candidate]);
        }
        const length = end - start;
        best = Math.max(best, length);
        if (firstSeen[mask] < 0) firstSeen[mask] = end;
    }
    return best;
}
