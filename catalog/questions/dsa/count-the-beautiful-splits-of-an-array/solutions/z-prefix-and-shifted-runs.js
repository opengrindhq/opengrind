/**
 * @param {number[]} nums
 * @return {number}
 */
function beautifulSplits(nums) {
    const n = nums.length;
    if (n < 3) return 0;
    // z[i]: how many elements from position i on match the start of nums
    const z = new Array(n).fill(0);
    z[0] = n;
    let left = 0, right = 0; // the box: the match found so far that reaches furthest right
    for (let i = 1; i < n; i++) {
        let known = 0;
        if (i < right) {
            const twin = i - left; // the same place at the start of nums
            const room = right - i; // elements left in the box
            known = Math.min(room, z[twin]);
        }
        z[i] = known;
        while (i + z[i] < n && nums[z[i]] === nums[i + z[i]]) z[i]++;
        if (i + z[i] > right) {
            left = i;
            right = i + z[i];
        }
    }
    let count = 0;
    for (let second = 1; second < n - 1; second++) { // the length of nums2
        let run = 0; // matches in a row between nums and nums moved by second
        for (let first = n - second - 1; first > 0; first--) { // the length of nums1
            const last = first + second; // where nums3 starts
            if (nums[first] === nums[last]) run++;
            else run = 0;
            // z[first] >= first: nums1 fits. run >= second: nums2 fits. A cut counts once even when both hold.
            if (run >= second || (first <= second && z[first] >= first)) count++;
        }
    }
    return count;
}
