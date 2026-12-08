/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minMoves(nums, k) {
    // The j-th one (from 0) has shifted position p - j; gathering makes a window's shifted positions equal.
    const adjusted = [];
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] === 1) adjusted.push(i - adjusted.length);
    }
    const count = adjusted.length;
    const pref = new Array(count + 1).fill(0);
    for (let i = 0; i < count; i++) pref[i + 1] = pref[i] + adjusted[i];

    let best = Infinity;
    for (let i = 0; i + k <= count; i++) {
        const mid = i + Math.floor(k / 2);
        const left = adjusted[mid] * (mid - i) - (pref[mid] - pref[i]);
        const right = (pref[i + k] - pref[mid + 1]) - adjusted[mid] * (i + k - 1 - mid);
        best = Math.min(best, left + right);
    }
    return best;
}
