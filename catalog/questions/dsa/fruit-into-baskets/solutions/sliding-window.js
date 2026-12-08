/**
 * @param {number[]} fruits
 * @return {number}
 */
function totalFruit(fruits) {
    const counts = new Map();
    let left = 0;
    let best = 0;
    for (let right = 0; right < fruits.length; right++) {
        counts.set(fruits[right], (counts.get(fruits[right]) || 0) + 1);
        while (counts.size > 2) {
            const gone = fruits[left];
            const remaining = counts.get(gone) - 1;
            if (remaining === 0) {
                counts.delete(gone);
            } else {
                counts.set(gone, remaining);
            }
            left++;
        }
        best = Math.max(best, right - left + 1);
    }
    return best;
}
