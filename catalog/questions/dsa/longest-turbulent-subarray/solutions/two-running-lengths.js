/**
 * @param {number[]} arr
 * @return {number}
 */
function maxTurbulenceSize(arr) {
    let best = 1;
    let up = 1;    // longest valid run ending here whose last step rose
    let down = 1;  // longest valid run ending here whose last step fell
    for (let i = 1; i < arr.length; i++) {
        if (arr[i - 1] < arr[i]) {
            [up, down] = [down + 1, 1];
        } else if (arr[i - 1] > arr[i]) {
            [up, down] = [1, up + 1];
        } else {
            up = 1;
            down = 1;
        }
        best = Math.max(best, up, down);
    }
    return best;
}
