function lastIndex(arr, x) {
    for (let i = arr.length - 1; i >= 0; i--) {
        if (arr[i] === x) return i;
    }
    return -1;
}
