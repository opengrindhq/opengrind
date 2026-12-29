/**
 * @param {number[]} fruits
 * @param {number[]} baskets
 * @return {number}
 */
function numOfUnplacedFruits(fruits, baskets) {
    const taken = new Array(baskets.length).fill(false);
    let unplaced = 0;
    for (let i = 0; i < fruits.length; i++) {
        const fruit = fruits[i];
        let placed = false;
        for (let j = 0; j < baskets.length; j++) {
            const capacity = baskets[j];
            const free = !taken[j];
            const fits = capacity >= fruit;
            if (free && fits) {
                taken[j] = true;
                placed = true;
                break;
            }
        }
        if (!placed) unplaced++;
    }
    return unplaced;
}
