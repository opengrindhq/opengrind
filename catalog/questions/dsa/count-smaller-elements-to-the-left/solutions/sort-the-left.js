function countSmallerLeft(arr, k) {
    const target = arr[k];
    const left = arr.slice(0, k).sort((a, b) => a - b);
    let count = 0;
    for (const value of left) {
        if (value >= target) {
            break;
        }
        count++;
    }
    return count;
}
