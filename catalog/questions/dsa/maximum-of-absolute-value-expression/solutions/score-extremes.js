/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @return {number}
 */
function maxAbsValExpr(arr1, arr2) {
    const n = arr1.length;
    let best = 0;
    for (const s1 of [1, -1]) {
        for (const s2 of [1, -1]) {
            let high = -Infinity;
            let low = Infinity;
            for (let i = 0; i < n; i++) {
                const score = s1 * arr1[i] + s2 * arr2[i] + i;
                high = Math.max(high, score);
                low = Math.min(low, score);
            }
            best = Math.max(best, high - low);
        }
    }
    return best;
}
