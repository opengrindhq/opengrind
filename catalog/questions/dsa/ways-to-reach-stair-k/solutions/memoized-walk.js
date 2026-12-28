/**
 * @param {number} k
 * @return {number}
 */
function waysToReachStair(k) {
    const highest = k + 1;  // above this stair, Alice can never come back down to k
    const memo = new Map();
    const ways = (stair, jump, afterDown) => {
        if (stair > highest) return 0;
        const state = `${stair},${jump},${afterDown}`;
        if (memo.has(state)) return memo.get(state);
        const here = stair === k ? 1 : 0;
        let move = 2 ** jump;
        const landing = stair + move;
        const byJump = ways(landing, jump + 1, false);
        let byDown = 0;
        if (stair > 0 && !afterDown) {
            move = -1;
            byDown = ways(stair + move, jump, true);
        }
        const total = here + byJump + byDown;
        memo.set(state, total);
        return total;
    };
    return ways(1, 0, false);
}
