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
            const pairs = need / 2;
            for (let i = 0; i < pairs; i++) original.push(0);
            count.set(0, 0);
            continue;
        }
        const partner = 2 * value;
        const available = count.get(partner) || 0;
        if (available < need) return [];
        count.set(partner, available - need);
        for (let i = 0; i < need; i++) original.push(value);
        count.set(value, 0);
    }
    return original;
}
