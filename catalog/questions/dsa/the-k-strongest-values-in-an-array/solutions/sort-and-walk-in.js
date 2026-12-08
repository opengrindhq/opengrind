/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number[]}
 */
function getStrongest(arr, k) {
    const ordered = [...arr].sort((a, b) => a - b);
    const centre = ordered[(ordered.length - 1) >> 1];
    let left = 0, right = ordered.length - 1;
    const picked = [];
    while (picked.length < k) {
        // On a distance tie the right end holds the bigger value, so it is the stronger one.
        if (Math.abs(ordered[right] - centre) >= Math.abs(ordered[left] - centre)) {
            picked.push(ordered[right--]);
        } else {
            picked.push(ordered[left++]);
        }
    }
    return picked;
}
