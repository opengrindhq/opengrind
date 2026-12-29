/**
 * @param {number[]} nums
 * @return {number[]}
 */
function findPermutation(nums) {
    const n = nums.length;
    const perm = new Array(n).fill(0);
    const placed = new Array(n).fill(false);
    let bestCost = -1;
    let bestPerm = null;

    // Fill position `i` with each unplaced value, smallest first. The orders then come smallest first too,
    // so replacing the best only on a lower cost keeps the first of equals.
    function place(i) {
        if (i === n) {
            let cost = 0;
            for (let p = 0; p < n; p++) cost += Math.abs(perm[p] - nums[perm[(p + 1) % n]]);
            if (bestCost < 0 || cost < bestCost) {
                bestCost = cost;
                bestPerm = perm.slice();
            }
            return;
        }
        for (let value = 0; value < n; value++) {
            if (placed[value]) continue;
            placed[value] = true;
            perm[i] = value;
            place(i + 1);
            placed[value] = false;
        }
    }

    place(0);
    return bestPerm;
}
