/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @param {number[]} arr3
 * @return {number[]}
 */
function intersectionOfThree(arr1, arr2, arr3) {
    let i = 0, j = 0, k = 0;
    const result = [];
    while (i < arr1.length && j < arr2.length && k < arr3.length) {
        const a = arr1[i], b = arr2[j], c = arr3[k];
        if (a === b && b === c) {
            result.push(a);
            i++;
            j++;
            k++;
        } else {
            // A list with a larger front has no copy of the smallest left, so drop the smallest wherever it leads.
            const smallest = Math.min(a, b, c);
            if (a === smallest) i++;
            if (b === smallest) j++;
            if (c === smallest) k++;
        }
    }
    return result;
}
