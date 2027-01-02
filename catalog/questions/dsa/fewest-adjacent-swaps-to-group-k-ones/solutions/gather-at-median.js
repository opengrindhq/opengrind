/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minMoves(nums, k) {
    // The one at position p has zeros.length ones before it, so the other cells before it are zeros.
    const zeros = [];
    for (let p = 0; p < nums.length; p++) {
        if (nums[p] === 1) zeros.push(p - zeros.length);
    }
    const count = zeros.length;
    const pref = new Array(count + 1).fill(0); // pref[j] is the total of the first j counts
    for (let j = 0; j < count; j++) pref[j + 1] = pref[j] + zeros[j];

    let best = Infinity;
    for (let i = 0; i + k <= count; i++) {
        const mid = i + Math.floor(k / 2);
        const level = zeros[mid]; // the middle one stays where it is
        const leftCount = mid - i;
        const rightCount = i + k - 1 - mid;
        const leftSum = pref[mid] - pref[i];
        const rightSum = pref[i + k] - pref[mid + 1];
        const left = level * leftCount - leftSum; // swaps for the ones before the middle
        const right = rightSum - level * rightCount; // swaps for the ones after it
        best = Math.min(best, left + right);
    }
    return best;
}
