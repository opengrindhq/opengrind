/**
 * @param {number[]} nums
 * @return {number}
 */
function beautifulSplits(nums) {
    const n = nums.length;
    let count = 0;
    for (let first = 1; first < n - 1; first++) { // the length of nums1
        for (let second = 1; second < n - first; second++) { // the length of nums2
            const last = first + second; // where nums3 starts
            const third = n - last; // the length of nums3
            // how many elements of nums1 match the start of nums2
            let front = 0;
            if (first <= second) {
                while (front < first && nums[front] === nums[first + front]) front++;
            }
            // how many elements of nums2 match the start of nums3
            let middle = 0;
            if (second <= third) {
                while (middle < second && nums[first + middle] === nums[last + middle]) middle++;
            }
            if (front === first || middle === second) count++;
        }
    }
    return count;
}
