/**
 * @param {number[]} stones
 * @return {number}
 */
function lastStoneWeight(stones) {
    let total = 0;
    for (const w of stones) total += w;
    const reachable = new Array(total + 1).fill(false);  // reachable[s]: some group of stones weighs s
    reachable[0] = true;
    for (const w of stones) {
        for (let s = total; s >= w; s--) {
            if (reachable[s - w]) reachable[s] = true;
        }
    }
    let best = 0;
    for (let s = 0; s <= Math.floor(total / 2); s++) {
        if (reachable[s]) best = s;
    }
    return total - 2 * best;
}
