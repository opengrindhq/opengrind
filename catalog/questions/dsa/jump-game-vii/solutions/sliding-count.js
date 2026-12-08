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
    let ahead = 0;
    for (let i = 1; i < n; i++) {
        if (i >= minJump && reachable[i - minJump]) ahead++;
        if (i > maxJump && reachable[i - maxJump - 1]) ahead--;
        reachable[i] = s[i] === "0" && ahead > 0;
    }
    return reachable[n - 1];
}
