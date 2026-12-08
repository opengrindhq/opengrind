/**
 * @param {number} k
 * @return {number}
 */
function waysToReachStair(k) {
    const memo = new Map();
    const ways = (stair, jump, afterDown) => {
        if (stair > k + 1) return 0;  // from above k + 1, no step down chain can come back
        const key = `${stair},${jump},${afterDown}`;
        if (memo.has(key)) return memo.get(key);
        let total = stair === k ? 1 : 0;
        total += ways(stair + 2 ** jump, jump + 1, false);
        if (stair > 0 && !afterDown) total += ways(stair - 1, jump, true);
        memo.set(key, total);
        return total;
    };
    return ways(1, 0, false);
}
