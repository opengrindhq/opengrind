/**
 * @param {number[]} fruits
 * @param {number[]} baskets
 * @return {number}
 */
function numOfUnplacedFruits(fruits, baskets) {
    const taken = new Array(baskets.length).fill(false);
    let unplaced = 0;
    for (const fruit of fruits) {
        let placed = false;
        for (let j = 0; j < baskets.length; j++) {
            if (!taken[j] && baskets[j] >= fruit) {
                taken[j] = true;
                placed = true;
                break;
            }
        }
        if (!placed) unplaced++;
    }
    return unplaced;
}
