/**
 * @param {number[]} arr
 * @return {number[]}
 */
function pancakeSort(arr) {
    const cur = arr.slice();
    const flips = [];
    const flipTop = (k) => {
        for (let l = 0, r = k - 1; l < r; l++, r--) {
            [cur[l], cur[r]] = [cur[r], cur[l]];
        }
        flips.push(k);
    };
    for (let size = cur.length; size >= 2; size--) {
        const i = cur.indexOf(size);
        if (i === size - 1) continue;
        if (i > 0) flipTop(i + 1);
        flipTop(size);
    }
    return flips;
}
