function merge(nums1, m, nums2, n) {
    for (let j = 0; j < n; j++) {
        nums1[m + j] = nums2[j];
    }
    nums1.sort((a, b) => a - b); // without the comparison, sort compares the numbers as text
}
