/**
 * @param {number[][]} fruits
 * @param {number} startPos
 * @param {number} k
 * @return {number}
 */
function maxTotalFruits(fruits, startPos, k) {
    let best = 0, total = 0, left = 0;
    for (let right = 0; right < fruits.length; right++) {
        total += fruits[right][1];
        const rightPos = fruits[right][0];
        // Covering the run from its left spot to its right spot costs the gap between them, plus the
        // shorter trip from the start to one of those two ends.
        while (left <= right &&
               (rightPos - fruits[left][0]) +
               Math.min(Math.abs(startPos - fruits[left][0]), Math.abs(startPos - rightPos)) > k) {
            total -= fruits[left][1];
            left++;
        }
        best = Math.max(best, total);
    }
    return best;
}
