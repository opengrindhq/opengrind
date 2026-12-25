function countValues(arr1) {
    const largest = Math.max(...arr1);
    const count = new Array(largest + 1).fill(0); // one counter for each value from 0 to the largest
    for (const v of arr1) count[v]++;
    return count;
}

/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @return {number[]}
 */
function relativeSortArray(arr1, arr2) {
    const left = countValues(arr1); // left[v]: copies of v that the walk along arr2 has not written
    const result = [];
    for (const v of arr2) {
        const copies = left[v];
        for (let c = 0; c < copies; c++) result.push(v);
        left[v] = 0; // written, so the last walk passes over it
    }
    for (let v = 0; v < left.length; v++) {
        const copies = left[v]; // 0 for a value arr2 used up or arr1 never had
        for (let c = 0; c < copies; c++) result.push(v);
    }
    return result;
}
