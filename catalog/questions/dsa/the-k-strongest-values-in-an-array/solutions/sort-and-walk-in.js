/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number[]}
 */
function getStrongest(arr, k) {
    const ordered = [...arr].sort((a, b) => a - b);
    const middle = Math.floor((ordered.length - 1) / 2);
    const centre = ordered[middle];
    let left = 0, right = ordered.length - 1;
    const picked = [];
    while (picked.length < k) {
        const low = ordered[left], high = ordered[right];
        const lowGap = Math.abs(low - centre);
        const highGap = Math.abs(high - centre);
        // On a distance tie the right end holds the bigger value, so it is the stronger one.
        if (highGap >= lowGap) {
            picked.push(high);
            right--;
        } else {
            picked.push(low);
            left++;
        }
    }
    return picked;
}
