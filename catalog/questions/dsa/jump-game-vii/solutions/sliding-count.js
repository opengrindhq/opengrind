/**
 * @param {string} s
 * @param {number} minJump
 * @param {number} maxJump
 * @return {boolean}
 */
function canReach(s, minJump, maxJump) {
    const n = s.length;
    const reachable = new Array(n).fill(false);
    reachable[0] = true;
    let ahead = 0;  // how many positions from start to end are reachable
    for (let i = 1; i < n; i++) {
        const start = Math.max(0, i - maxJump);
        const end = i - minJump;
        if (end >= 0 && reachable[end]) ahead++;
        if (start > 0 && reachable[start - 1]) ahead--;
        reachable[i] = s[i] === "0" && ahead > 0;
    }
    return reachable[n - 1];
}
