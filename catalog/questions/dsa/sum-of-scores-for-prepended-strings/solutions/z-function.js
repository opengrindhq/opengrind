/**
 * @param {string} s
 * @return {number}
 */
function sumScores(s) {
    const n = s.length;
    const z = new Array(n).fill(0);
    z[0] = n;  // the whole string matches itself
    let total = n;
    let left = 0, right = 0;  // the box: the match found so far that reaches furthest right
    for (let i = 1; i < n; i++) {
        let known = 0;
        if (i < right) {
            const twin = i - left;  // the same place in the front of s
            const room = right - i;  // letters left in the box
            known = Math.min(room, z[twin]);
        }
        z[i] = known;
        while (i + z[i] < n && s[z[i]] === s[i + z[i]]) {
            z[i]++;
        }
        if (i + z[i] > right) {
            left = i;
            right = i + z[i];
        }
        total += z[i];
    }
    return total;
}
