/**
 * @param {number[]} arr
 * @param {number[]} brr
 * @param {number} k
 * @return {number}
 */
function minCost(arr, brr, k) {
    // Fixing every position where it stands.
    let inPlace = 0;
    for (let i = 0; i < arr.length; i++) inPlace += Math.abs(arr[i] - brr[i]);
    // One rearrangement, cut into single elements, followed by fixing the gaps between sorted pairs.
    const sortedArr = [...arr].sort((a, b) => a - b);
    const sortedBrr = [...brr].sort((a, b) => a - b);
    let rearranged = k;
    for (let i = 0; i < arr.length; i++) rearranged += Math.abs(sortedArr[i] - sortedBrr[i]);
    return Math.min(inPlace, rearranged);
}
