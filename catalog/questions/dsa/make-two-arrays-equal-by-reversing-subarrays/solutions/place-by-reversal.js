/**
 * @param {number[]} target
 * @param {number[]} arr
 * @return {boolean}
 */
function canBeEqual(target, arr) {
    const items = [...arr];
    const n = items.length;
    for (let start = 0; start < n; start++) {
        const wanted = target[start];
        let found = start;
        while (found < n - 1 && items[found] !== wanted) found++;
        if (items[found] !== wanted) return false; // a reversal never makes a value that isn't there
        // The run from start to found ends with the wanted value, so reversing it puts that value first.
        for (let left = start, right = found; left < right; left++, right--) {
            [items[left], items[right]] = [items[right], items[left]];
        }
    }
    return true;
}
