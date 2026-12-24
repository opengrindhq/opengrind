/**
 * @param {number[]} arr
 * @return {number}
 */
function longestMountain(arr) {
    let best = 0, up = 0, down = 0;
    for (let i = 1; i < arr.length; i++) {
        if (arr[i] > arr[i - 1]) {
            if (down > 0) {
                // A new climb after a fall: the old mountain is over.
                up = 0;
                down = 0;
            }
            up++;
        } else if (arr[i] < arr[i - 1] && up > 0) {
            down++;
            const length = up + 1 + down;
            best = Math.max(best, length);
        } else {
            // A level step, or a fall with no climb before it: start again here.
            up = 0;
            down = 0;
        }
    }
    return best;
}
