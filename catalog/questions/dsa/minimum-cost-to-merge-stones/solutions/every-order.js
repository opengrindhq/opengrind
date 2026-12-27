/**
 * @param {number[]} stones
 * @param {number} k
 * @return {number}
 */
function mergeStones(stones, k) {
    const n = stones.length;
    if ((n - 1) % (k - 1) !== 0) return -1;
    if (n === 1) return 0;
    let cheapest = Infinity;
    for (let start = 0; start + k <= n; start++) { // the k neighbouring piles merged first
        let move = 0;
        for (let i = start; i < start + k; i++) move += stones[i];
        const row = [...stones.slice(0, start), move, ...stones.slice(start + k)];
        const cost = move + mergeStones(row, k);
        if (cost < cheapest) cheapest = cost;
    }
    return cheapest;
}
