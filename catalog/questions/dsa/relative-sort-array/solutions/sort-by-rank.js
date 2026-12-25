/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @return {number[]}
 */
function relativeSortArray(arr1, arr2) {
    const last = arr2.length;
    const rank = new Map();
    arr2.forEach((v, i) => rank.set(v, i));
    const ranked = [];
    for (const v of arr1) {
        // A value that arr2 never names ranks after every value it does.
        const r = rank.has(v) ? rank.get(v) : last;
        ranked.push([r, v]);
    }
    // Compare by rank first, then by value, so the leftover values come out in ascending order.
    ranked.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    return ranked.map(([, v]) => v);
}
