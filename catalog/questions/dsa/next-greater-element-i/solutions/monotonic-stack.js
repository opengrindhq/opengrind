function nextGreaterElement(nums1, nums2) {
    const nextGreater = new Map();
    const waiting = [];
    for (const value of nums2) {
        while (waiting.length && waiting[waiting.length - 1] < value) {
            nextGreater.set(waiting.pop(), value);
        }
        waiting.push(value);
    }
    return nums1.map((value) => (nextGreater.has(value) ? nextGreater.get(value) : -1));
}
