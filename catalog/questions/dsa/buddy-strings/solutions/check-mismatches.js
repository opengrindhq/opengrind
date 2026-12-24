/**
 * @param {string} s
 * @param {string} goal
 * @return {boolean}
 */
function buddyStrings(s, goal) {
    if (s.length !== goal.length) return false;
    const diff = [];
    for (let i = 0; i < s.length; i++) {
        if (s[i] !== goal[i]) {
            diff.push(i);
            if (diff.length > 2) return false;
        }
    }
    if (diff.length === 0) {
        const seen = new Set();
        for (const ch of s) {
            if (seen.has(ch)) return true;
            seen.add(ch);
        }
        return false;
    }
    if (diff.length !== 2) return false;
    const [first, second] = diff;
    return s[first] === goal[second] && s[second] === goal[first];
}
