/**
 * @param {number[]} room1
 * @param {number[]} room2
 * @return {boolean}
 */
function canFirstPlayerWin(room1, room2) {
    const sum = (xs) => xs.reduce((s, x) => s + x, 0);
    return sum(room1) !== sum(room2);
}
