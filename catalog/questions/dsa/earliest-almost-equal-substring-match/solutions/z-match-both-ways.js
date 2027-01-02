/**
 * @param {string} line
 * @return {number[]}
 */
function zFunction(line) {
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
    return z;
}

/**
 * @param {string} s
 * @param {string} pattern
 * @return {number}
 */
function minStartingIndex(s, pattern) {
    const n = s.length, m = pattern.length;
    const reversedS = s.split("").reverse().join("");
    const reversedPattern = pattern.split("").reverse().join("");
    const fronts = zFunction(pattern + "#" + s);
    const backs = zFunction(reversedPattern + "#" + reversedS);
    const need = m - 1; // all the letters but one
    for (let start = 0; start + m <= n; start++) {
        const end = start + m - 1;
        const mirror = m + 1 + (n - 1 - end); // where s[end] sits in the reversed line
        const front = fronts[m + 1 + start]; // letters that agree, reading from the left
        const back = backs[mirror]; // letters that agree, reading from the right
        const agree = front + back;
        if (agree >= need) return start;
    }
    return -1;
}
