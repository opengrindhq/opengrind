/**
 * @param {number[]} room1
 * @param {number[]} room2
 * @return {boolean}
 */
function canFirstPlayerWin(room1, room2) {
    let total1 = 0;
    let total2 = 0;
    for (const size of room1) total1 += size;
    for (const size of room2) total2 += size;
    return total1 !== total2;
}
