/**
 * @param {number[]} nums
 * @return {number}
 */
function reversePairs(nums) {
    const n = nums.length;
    const a = nums.slice();
    const merged = new Array(n).fill(0);
    let count = 0;
    for (let width = 1; width < n; width *= 2) {
        for (let lo = 0; lo + width < n; lo += 2 * width) {
            const mid = lo + width;
            const hi = Math.min(lo + 2 * width, n);
            // Both blocks are sorted, so j only moves forward as the left numbers grow.
            let j = mid;
            for (let i = lo; i < mid; i++) {
                while (j < hi && a[i] > 2 * a[j]) j++;
                const matches = j - mid;
                count += matches;
            }
            // Merge the two sorted blocks.
            let left = lo, right = mid, k = lo;
            while (left < mid && right < hi) {
                merged[k++] = a[left] <= a[right] ? a[left++] : a[right++];
            }
            while (left < mid) merged[k++] = a[left++];
            while (right < hi) merged[k++] = a[right++];
            for (let t = lo; t < hi; t++) a[t] = merged[t];
        }
    }
    return count;
}
