function countSmallerLeft(arr, k) {
    let count = 0;
    for (let i = 0; i < k; i++) {
        if (arr[i] < arr[k]) {
            count++;
        }
    }
    return count;
}
