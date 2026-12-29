/**
 * @param {string} s
 * @return {number}
 */
function numberOfWays(s) {
    const n = s.length;
    let ways = 0;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            // The middle pick must be the other type.
            if (s[j] === s[i]) continue;
            for (let k = j + 1; k < n; k++) {
                if (s[k] === s[i]) ways++;
            }
        }
    }
    return ways;
}
