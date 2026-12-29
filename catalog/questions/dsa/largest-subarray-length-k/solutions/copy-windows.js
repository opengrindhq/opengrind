/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function largestSubarray(nums, k) {
    const last = nums.length - k; // the last start with room for k numbers
    let best = nums.slice(0, k);
    for (let start = 1; start <= last; start++) {
        const window = nums.slice(start, start + k);
        let spot = 0; // compare spot by spot, from the first
        while (spot < k - 1 && window[spot] === best[spot]) spot++;
        if (window[spot] > best[spot]) best = window;
    }
    return best;
}
