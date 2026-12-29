function scan(values, wanted) {
    for (let position = 0; position < values.length; position++) {
        if (values[position] === wanted) return position;
    }
    return values.length; // not there: every value was compared
}

function findIntersectionValues(nums1, nums2) {
    let answer1 = 0, answer2 = 0;
    for (const x of nums1) {
        const stop2 = scan(nums2, x);
        if (stop2 < nums2.length) answer1++;
    }
    for (const y of nums2) {
        const stop1 = scan(nums1, y);
        if (stop1 < nums1.length) answer2++;
    }
    return [answer1, answer2];
}
