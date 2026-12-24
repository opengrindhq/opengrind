/**
 * @param {number[]} arr
 * @return {number[]}
 */
function pancakeSort(arr) {
    const flip = (stack, k) => stack.slice(0, k).reverse().concat(stack.slice(k));

    let cur = arr.slice();
    const flips = [];
    // Settle the largest unsettled value first; the values above it are already in their final places.
    for (let size = cur.length; size >= 2; size--) {
        const i = cur.indexOf(size);
        if (i === size - 1) continue;
        let lifted = cur;
        if (i > 0) {
            // Bring the value to the top of the stack.
            lifted = flip(cur, i + 1);
            flips.push(i + 1);
        }
        // Now it is on top, so one flip drops it into its own slot.
        cur = flip(lifted, size);
        flips.push(size);
    }
    return flips;
}
