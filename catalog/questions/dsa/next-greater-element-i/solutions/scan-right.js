function nextGreaterElement(nums1, nums2) {
    const answer = [];
    for (const value of nums1) {
        const place = nums2.indexOf(value);
        let found = -1;
        for (let j = place + 1; j < nums2.length; j++) {
            if (nums2[j] > value) {
                found = nums2[j];
                break;
            }
        }
        answer.push(found);
    }
    return answer;
}
