function sumMaxMin(arr) {
    let lo = arr[0], hi = arr[0];
    for (let i = 1; i < arr.length; i++) {
        if (arr[i] < lo) lo = arr[i];
        else if (arr[i] > hi) hi = arr[i];
    }
    return lo + hi;
}
