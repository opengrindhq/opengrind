function rearrangeAlternate(arr) {
    let low = 0, high = arr.length - 1;
    const out = [];
    let takeHigh = true;
    while (low <= high) {
        if (takeHigh) out.push(arr[high--]);
        else out.push(arr[low++]);
        takeHigh = !takeHigh;
    }
    return out;
}
