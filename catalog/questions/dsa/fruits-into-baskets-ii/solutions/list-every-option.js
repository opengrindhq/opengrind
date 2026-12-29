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
        const options = [];
        for (let j = 0; j < baskets.length; j++) {
            const capacity = baskets[j];
            if (!taken[j] && capacity >= fruit) options.push(j);
        }
        if (options.length > 0) {
            const chosen = options[0];
            taken[chosen] = true;
        } else {
            unplaced++;
        }
    }
    return unplaced;
}
