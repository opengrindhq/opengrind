/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number}
 */
function countTurnedAway(arr, k) {
    const seated = [];
    let turned = 0;
    for (let i = 0; i < arr.length; i++) {
        const v = arr[i];
        let arrived = false;
        let checked = 0;
        for (let j = 0; j < i; j++) {
            checked++;
            if (arr[j] === v) {
                arrived = true;
                break;
            }
        }
        if (!arrived) {
            if (seated.length < k) seated.push(v);
            else turned++;
        } else if (seated.includes(v)) {
            seated.splice(seated.indexOf(v), 1);
        }
    }
    return turned;
}
