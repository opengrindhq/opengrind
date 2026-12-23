/**
 * @param {number[]} piles
 * @param {number} h
 * @return {number}
 */
function minEatingSpeed(piles, h) {
    let low = 1, high = 1;
    for (const pile of piles) {
        high = Math.max(high, pile);
    }
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        let hours = 0;
        for (const pile of piles) {
            hours += Math.ceil(pile / mid);
        }
        if (hours <= h) {
            high = mid;  // mid fits, so every faster speed does too; mid may still be the smallest
        } else {
            low = mid + 1;  // mid is too slow, so every slower speed is too
        }
    }
    return low;
}
