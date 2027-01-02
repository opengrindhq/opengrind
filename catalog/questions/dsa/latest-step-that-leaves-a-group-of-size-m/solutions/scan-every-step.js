/**
 * @param {number[]} arr
 * @param {number} m
 * @return {number}
 */
function findLatestStep(arr, m) {
    const n = arr.length;
    const row = new Array(n + 1).fill(0); // row[i] is 1 once cell i is filled; cell 0 is not used
    let last = -1;
    for (let step = 1; step <= n; step++) {
        const pos = arr[step - 1];
        row[pos] = 1;
        // Read the whole row and measure every group in it.
        const sizes = [];
        let size = 0;
        for (let cell = 1; cell <= n; cell++) {
            if (row[cell] === 1) {
                size++;
            } else if (size > 0) {
                sizes.push(size);
                size = 0;
            }
        }
        if (size > 0) sizes.push(size); // the group that reaches the end of the row
        if (sizes.includes(m)) last = step;
    }
    return last;
}
