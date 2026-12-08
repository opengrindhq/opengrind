/**
 * @param {number[]} nums
 * @return {number}
 */
function reversePairs(nums) {
    const n = nums.length;
    const a = nums.slice();
    const buf = new Array(n).fill(0);
    let count = 0;
    for (let width = 1; width < n; width *= 2) {
        for (let lo = 0; lo + width < n; lo += 2 * width) {
            const mid = lo + width;
            const hi = Math.min(lo + 2 * width, n);
            // Both halves are sorted: count the qualifying right numbers for each left number.
            let j = mid;
            for (let i = lo; i < mid; i++) {
                while (j < hi && a[i] > 2 * a[j]) j++;
                count += j - mid;
            }
            // Merge the two sorted halves.
            let p = lo, q = mid, k = lo;
            while (p < mid && q < hi) {
                buf[k++] = a[p] <= a[q] ? a[p++] : a[q++];
            }
            while (p < mid) buf[k++] = a[p++];
            while (q < hi) buf[k++] = a[q++];
            for (let t = lo; t < hi; t++) a[t] = buf[t];
        }
    }
    return count;
}
