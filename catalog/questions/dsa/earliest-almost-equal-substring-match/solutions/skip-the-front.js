/**
 * @param {string} s
 * @param {string} pattern
 * @return {number}
 */
function minStartingIndex(s, pattern) {
    const n = s.length, m = pattern.length;
    const line = pattern + "#" + s;
    const size = line.length;
    const z = new Array(size).fill(0);
    let left = 0, right = 0; // the box: the match found so far that reaches furthest right
    for (let i = 1; i < size; i++) {
        let known = 0;
        if (i < right) {
            const twin = i - left; // the same place in the front of line
            const room = right - i; // letters left in the box
            known = Math.min(room, z[twin]);
        }
        z[i] = known;
        while (i + z[i] < size && line[z[i]] === line[i + z[i]]) z[i]++;
        if (i + z[i] > right) {
            left = i;
            right = i + z[i];
        }
    }
    for (let start = 0; start + m <= n; start++) {
        const front = z[m + 1 + start]; // letters that agree before the first difference
        let k = front + 1; // forgive that one letter and read on
        while (k < m && s[start + k] === pattern[k]) k++;
        if (k >= m) return start;
    }
    return -1;
}
