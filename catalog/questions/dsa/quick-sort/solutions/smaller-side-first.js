/**
 * @param {number[]} nums
 * @return {number[]}
 */
function quickSort(nums) {
    const a = nums.slice();
    sortPiece(a, 0, a.length - 1);
    return a;
}

function sortPiece(a, lo, hi) {
    while (lo < hi) {
        const pivot = a[hi];
        let i = lo;
        for (let j = lo; j < hi; j++) {
            if (a[j] < pivot) {
                [a[i], a[j]] = [a[j], a[i]];
                i++;
            }
        }
        [a[i], a[hi]] = [a[hi], a[i]];
        const before = i - lo;
        const after = hi - i;
        // Recurse into the smaller side so the depth stays near log n; loop over the larger side.
        if (before < after) {
            sortPiece(a, lo, i - 1);
            lo = i + 1;
        } else {
            sortPiece(a, i + 1, hi);
            hi = i - 1;
        }
    }
}
