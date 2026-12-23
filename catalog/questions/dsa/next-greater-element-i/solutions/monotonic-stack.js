function nextGreaterElement(nums1, nums2) {
    const answer = [];
    const nextGreater = new Map();
    const waiting = []; // values still looking for a larger one, largest at the bottom
    for (const value of nums2) {
        while (waiting.length && waiting[waiting.length - 1] < value) {
            const smaller = waiting.pop();
            nextGreater.set(smaller, value);
        }
        waiting.push(value);
    }
    for (const asked of nums1) {
        const found = nextGreater.has(asked) ? nextGreater.get(asked) : -1;
        answer.push(found);
    }
    return answer;
}
