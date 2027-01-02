/**
 * @param {number[]} room1
 * @param {number[]} room2
 * @return {boolean}
 */
function canFirstPlayerWin(room1, room2) {
    return firstOutlasts(room1, room2) || firstOutlasts(room2, room1);
}

function firstOutlasts(firstRoom, secondRoom) {
    const firstLeft = [...firstRoom];
    const secondLeft = [...secondRoom];
    while (takeOne(firstLeft)) {
        if (!takeOne(secondLeft)) return true; // the second player can't move
    }
    return false; // the first player can't move
}

function takeOne(baskets) {
    while (baskets.length > 0 && baskets[baskets.length - 1] <= 0) baskets.pop(); // this basket is empty
    if (baskets.length === 0) return false;
    baskets[baskets.length - 1]--;
    return true;
}
