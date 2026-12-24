/**
 * @param {string} start
 * @param {string} result
 * @return {boolean}
 */
function canTransform(start, result) {
    const n = start.length;
    let i = 0, j = 0;
    while (true) {
        while (i < n && start[i] === 'X') i++;
        while (j < n && result[j] === 'X') j++;
        if (i === n || j === n) return i === n && j === n;
        const letter = start[i];
        if (letter !== result[j]) return false;
        // An L can only move left and an R can only move right.
        if (letter === 'L' && i < j) return false;
        if (letter === 'R' && i > j) return false;
        i++;
        j++;
    }
}
