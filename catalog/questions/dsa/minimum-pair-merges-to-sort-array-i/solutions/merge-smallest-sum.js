/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumPairMerges(nums) {
    const a = nums.slice();
    let steps = 0;
    while (true) {
        let sorted = true;
        let best = -1;  // leftmost pair with the smallest sum
        for (let i = 0; i + 1 < a.length; i++) {
            if (a[i] > a[i + 1]) {
                sorted = false;
            }
            if (best === -1 || a[i] + a[i + 1] < a[best] + a[best + 1]) {
                best = i;
            }
        }
        if (sorted) {
            return steps;
        }
        a.splice(best, 2, a[best] + a[best + 1]);
        steps++;
    }
}
