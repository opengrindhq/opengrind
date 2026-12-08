/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @return {number[]}
 */
function relativeSortArray(arr1, arr2) {
    const count = new Array(1001).fill(0);
    for (const v of arr1) count[v]++;
    const result = [];
    for (const v of arr2) {
        for (let c = 0; c < count[v]; c++) result.push(v);
        count[v] = 0;
    }
    for (let v = 0; v <= 1000; v++) {
        for (let c = 0; c < count[v]; c++) result.push(v);
    }
    return result;
}
