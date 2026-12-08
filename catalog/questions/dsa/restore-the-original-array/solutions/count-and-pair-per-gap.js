/**
 * @param {number[]} nums
 * @return {number[]}
 */
function recoverArray(nums) {
    const values = [...nums].sort((a, b) => a - b);
    const lowest = values[0];
    for (const high of values) {
        const gap = high - lowest;
        if (gap <= 0 || gap % 2 !== 0) continue;
        const k = gap / 2;
        const counts = new Map();
        for (const v of values) counts.set(v, (counts.get(v) || 0) + 1);
        const keys = [...counts.keys()].sort((a, b) => a - b);
        const arr = [];
        let ok = true;
        for (const v of keys) {
            const c = counts.get(v);
            if (c === 0) continue;
            const have = counts.get(v + 2 * k) || 0;
            if (have < c) {
                ok = false;
                break;
            }
            counts.set(v + 2 * k, have - c);
            counts.set(v, 0);
            for (let t = 0; t < c; t++) arr.push(v + k);
        }
        if (ok) return arr;
    }
    return [];
}
