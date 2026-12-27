/**
 * @param {number[]} nums
 * @return {number[]}
 */
function recoverArray(nums) {
    const values = [...nums].sort((a, b) => a - b);
    const lowest = values[0];
    const distinct = [...new Set(values)];
    for (const high of distinct) {
        const gap = high - lowest;
        if (gap <= 0 || gap % 2 !== 0) continue;
        const k = gap / 2;
        const counts = new Map();
        for (const number of values) counts.set(number, (counts.get(number) || 0) + 1);
        const arr = [];
        let ok = true;
        for (const value of distinct) {
            const copies = counts.get(value);
            if (copies === 0) continue;
            const partner = value + 2 * k;
            const free = counts.get(partner) || 0;
            const left = free - copies;
            if (left < 0) {
                ok = false;
                break;
            }
            counts.set(partner, left);
            counts.set(value, 0);
            for (let t = 0; t < copies; t++) arr.push(value + k);
        }
        if (ok) return arr;
    }
    return [];
}
