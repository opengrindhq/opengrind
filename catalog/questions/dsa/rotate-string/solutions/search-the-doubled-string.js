/**
 * @param {string} s
 * @param {string} goal
 * @return {boolean}
 */
function rotateString(s, goal) {
    // Every shift of s is a piece of s + s, so one search covers them all.
    return s.length === goal.length && (s + s).includes(goal);
}
