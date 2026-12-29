/**
 * @param {number[]} arr
 * @param {number[]} brr
 * @param {number} k
 * @return {number}
 */
function minCost(arr, brr, k) {
    // Plan one: keep the order and fix every position where it stands.
    let inPlace = 0;
    for (let i = 0; i < arr.length; i++) {
        const gap = Math.abs(arr[i] - brr[i]);
        inPlace += gap;
    }
    // Plan two: pay k once, cut arr into single elements, and fix the gaps between sorted pairs.
    const sortedArr = [...arr].sort((a, b) => a - b);
    const sortedBrr = [...brr].sort((a, b) => a - b);
    let rearranged = k;
    for (let i = 0; i < arr.length; i++) {
        const pairGap = Math.abs(sortedArr[i] - sortedBrr[i]);
        rearranged += pairGap;
    }
    return Math.min(inPlace, rearranged);
}
