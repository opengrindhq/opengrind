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
    for (let i = 1; i < n; i++) {
        // A jump to i can start at any position from start to end. While end is negative, there is none.
        const start = Math.max(0, i - maxJump);
        const end = i - minJump;
        if (s[i] === "1") continue;
        for (let j = start; j <= end; j++) {
            if (reachable[j]) {
                reachable[i] = true;
                break;
            }
        }
    }
    return reachable[n - 1];
}
