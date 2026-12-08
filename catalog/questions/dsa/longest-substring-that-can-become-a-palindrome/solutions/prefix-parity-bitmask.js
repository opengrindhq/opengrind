/**
 * @param {string} s
 * @return {number}
 */
function longestPalindromeLength(s) {
    const firstSeen = new Array(1024).fill(-1);
    firstSeen[0] = 0;
    let mask = 0, best = 0;
    for (let end = 1; end <= s.length; end++) {
        mask ^= 1 << (s.charCodeAt(end - 1) - 48);
        for (let flip = -1; flip < 10; flip++) {
            const candidate = flip < 0 ? mask : mask ^ (1 << flip);
            if (firstSeen[candidate] >= 0) best = Math.max(best, end - firstSeen[candidate]);
        }
        if (firstSeen[mask] < 0) firstSeen[mask] = end;
    }
    return best;
}
