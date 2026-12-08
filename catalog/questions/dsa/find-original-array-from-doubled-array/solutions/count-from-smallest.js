/**
 * @param {number[]} changed
 * @return {number[]}
 */
function findOriginalArray(changed) {
    if (changed.length % 2 === 1) return [];
    const count = new Map();
    for (const x of changed) count.set(x, (count.get(x) || 0) + 1);
    const values = [...count.keys()].sort((a, b) => a - b);
    const original = [];
    for (const value of values) {
        const need = count.get(value);
        if (need === 0) continue;
        if (value === 0) {
            if (need % 2 === 1) return [];
            for (let i = 0; i < need / 2; i++) original.push(0);
            count.set(0, 0);
            continue;
        }
        const partner = count.get(2 * value) || 0;
        if (partner < need) return [];
        count.set(2 * value, partner - need);
        for (let i = 0; i < need; i++) original.push(value);
        count.set(value, 0);
    }
    return original;
}
