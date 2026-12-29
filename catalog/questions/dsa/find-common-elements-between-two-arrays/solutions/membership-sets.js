function findIntersectionValues(nums1, nums2) {
    const inNums1 = new Set(nums1);
    const inNums2 = new Set(nums2);
    let answer1 = 0, answer2 = 0;
    for (const x of nums1) {
        const inSecond = inNums2.has(x);
        if (inSecond) answer1++;
    }
    for (const y of nums2) {
        const inFirst = inNums1.has(y);
        if (inFirst) answer2++;
    }
    return [answer1, answer2];
}
