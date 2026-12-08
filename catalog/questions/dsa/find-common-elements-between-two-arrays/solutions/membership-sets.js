function findIntersectionValues(nums1, nums2) {
    const inNums1 = new Set(nums1);
    const inNums2 = new Set(nums2);
    let answer1 = 0, answer2 = 0;
    for (const value of nums1) {
        if (inNums2.has(value)) answer1++;
    }
    for (const value of nums2) {
        if (inNums1.has(value)) answer2++;
    }
    return [answer1, answer2];
}
