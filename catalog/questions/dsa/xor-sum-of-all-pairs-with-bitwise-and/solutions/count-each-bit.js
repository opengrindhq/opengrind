/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @return {number}
 */
function xorSumOfAndPairs(arr1, arr2) {
    let highest = 0;
    for (const a of arr1) highest = Math.max(highest, a);
    for (const b of arr2) highest = Math.max(highest, b);
    let result = 0;
    for (let bit = 0; highest >> bit > 0; bit++) {
        const place = 1 << bit;
        let ones1 = 0, ones2 = 0;
        for (const a of arr1) ones1 += (a >> bit) & 1;
        for (const b of arr2) ones2 += (b >> bit) & 1;
        // A pair keeps this bit only when both of its numbers have it.
        const pairs = ones1 * ones2;
        if (pairs % 2 === 1) result += place;
    }
    return result;
}
