/**
 * @param {number[]} fruits
 * @return {number}
 */
function totalFruit(fruits) {
    const n = fruits.length;
    let best = 0;
    for (let start = 0; start < n; start++) {
        const kinds = new Set();
        for (let right = start; right < n; right++) {
            kinds.add(fruits[right]);
            if (kinds.size > 2) {
                break;
            }
            const length = right - start + 1;
            best = Math.max(best, length);
        }
    }
    return best;
}
