/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number}
 */
function countTurnedAway(arr, k) {
    const arrived = new Set();
    const seated = new Set();
    let turned = 0;
    for (const v of arr) {
        if (!arrived.has(v)) {
            arrived.add(v);
            if (seated.size < k) seated.add(v);
            else turned++;
        } else {
            seated.delete(v);
        }
    }
    return turned;
}
