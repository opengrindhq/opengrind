function countSmallerLeft(arr, k) {
    const target = arr[k];
    let count = 0;
    for (let i = 0; i < k; i++) {
        if (arr[i] < target) {
            count++;
        }
    }
    return count;
}
