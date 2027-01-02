/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} maxChanges
 * @return {number}
 */
function minMoves(nums, k, maxChanges) {
    const n = nums.length;
    const created = Math.min(k, maxChanges);
    let best = Infinity;
    for (let a = 0; a < n; a++) {
        // A one already in the row costs its distance to a. A created one costs 2: create it beside a, slide it in.
        const distances = nums.map((_, i) => Math.abs(i - a));
        const slides = distances.filter((_, i) => nums[i] === 1);
        const prices = slides.concat(new Array(created).fill(2)).sort((x, y) => x - y);
        let total = 0;
        for (let i = 0; i < k; i++) total += prices[i];
        best = Math.min(best, total);
    }
    return best;
}
