function sortBiotonic(values) {
    let left = 0, right = values.length - 1;  // the head and the tail
    const result = [];
    while (left <= right) {
        const first = values[left];
        const last = values[right];
        // The waiting values still have one peak, so the smallest is at one of the two ends.
        if (first <= last) {
            result.push(first);
            left++;  // on to the next node
        } else {
            result.push(last);
            right--;  // back to the previous node
        }
    }
    return result;
}
