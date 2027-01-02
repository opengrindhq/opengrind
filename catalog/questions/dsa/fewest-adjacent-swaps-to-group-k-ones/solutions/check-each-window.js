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
    let best = Infinity;
    for (let i = 0; i + k <= zeros.length; i++) {
        const level = zeros[i + Math.floor(k / 2)]; // the middle one stays where it is
        let cost = 0;
        for (let j = i; j < i + k; j++) {
            const gap = Math.abs(zeros[j] - level); // swaps this one needs
            cost += gap;
        }
        best = Math.min(best, cost);
    }
    return best;
}
