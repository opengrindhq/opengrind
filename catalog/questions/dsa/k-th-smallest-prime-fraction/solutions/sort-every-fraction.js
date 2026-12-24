/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number[]}
 */
function kthSmallestPrimeFraction(arr, k) {
    const n = arr.length;
    const ordered = [];
    for (let i = 0; i < n; i++) {
        const top = arr[i];
        for (let j = i + 1; j < n; j++) {
            const bottom = arr[j];
            ordered.push([top, bottom]);
        }
    }
    // Cross-multiplying compares two fractions without dividing.
    ordered.sort((a, b) => a[0] * b[1] - b[0] * a[1]);
    const position = k - 1;  // places are counted from 1, positions from 0
    return ordered[position];
}
