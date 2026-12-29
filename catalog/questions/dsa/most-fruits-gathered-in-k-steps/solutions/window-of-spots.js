/**
 * @param {number[][]} fruits
 * @param {number} startPos
 * @param {number} k
 * @return {number}
 */
function maxTotalFruits(fruits, startPos, k) {
    let best = 0, total = 0, left = 0;
    for (let right = 0; right < fruits.length; right++) {
        const [rightPos, amount] = fruits[right];
        total += amount;
        while (left <= right) {
            const leftPos = fruits[left][0];
            // The cheapest walk goes to the nearer end of the run first, then across to the other end.
            let near = leftPos, far = rightPos;
            if (Math.abs(startPos - rightPos) < Math.abs(startPos - leftPos)) [near, far] = [far, near];
            const trip = Math.abs(startPos - near);
            const gap = Math.abs(far - near);
            const cost = trip + gap;
            if (cost <= k) break;
            // Too many steps: no longer run from this spot can fit either.
            total -= fruits[left][1];
            left++;
        }
        best = Math.max(best, total);
    }
    return best;
}
