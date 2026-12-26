/**
 * @param {number[]} arr
 * @return {number[]}
 */
function indexParityGaps(arr) {
    const running = [0, 0];
    const seen = [false, false];
    for (let i = 0; i < arr.length; i++) {
        const p = i % 2;
        if (!seen[p]) {
            running[p] = arr[i];
            seen[p] = true;
        } else {
            running[p] = Math.abs(running[p] - arr[i]);
        }
    }
    return running;
}
