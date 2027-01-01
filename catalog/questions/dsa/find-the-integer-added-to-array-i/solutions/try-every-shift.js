/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function addedInteger(nums1, nums2) {
    const target = [...nums2].sort((a, b) => a - b);
    for (const value of nums2) {
        const x = value - nums1[0]; // the shift that turns nums1[0] into this value
        const shifted = nums1.map((number) => number + x).sort((a, b) => a - b);
        if (shifted.every((number, i) => number === target[i])) return x;
    }
    return 0; // never reached: the input always has an answer
}
