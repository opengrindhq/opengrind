/**
 * @param {string} s
 * @param {string} goal
 * @return {boolean}
 */
function rotateString(s, goal) {
    const n = s.length;
    if (goal.length !== n) return false;
    for (let k = 0; k < n; k++) {
        // Shift k: the first k letters have moved behind the rest.
        const front = s.slice(0, k);
        const rest = s.slice(k);
        const shift = rest + front;
        if (shift === goal) return true;
    }
    return false;
}
