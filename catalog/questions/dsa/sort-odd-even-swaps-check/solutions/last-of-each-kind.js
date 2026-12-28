/**
 * @param {number[]} arr
 * @return {number}
 */
function canSortByParitySwaps(arr) {
    const last = [-1, -1]; // the last even value and the last odd value read; -1 is none yet
    for (const x of arr) {
        const parity = x % 2;
        const before = last[parity];
        if (x < before) return 0;
        last[parity] = x;
    }
    return 1;
}
