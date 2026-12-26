/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @param {number[]} arr3
 * @return {number[]}
 */
function intersectionOfThree(arr1, arr2, arr3) {
    const result = [];
    for (const x of arr1) {
        let found = false;
        for (const y of arr2) {
            for (const z of arr3) {
                if (x === y && y === z) found = true;
            }
        }
        if (found) result.push(x);
    }
    return result;
}
