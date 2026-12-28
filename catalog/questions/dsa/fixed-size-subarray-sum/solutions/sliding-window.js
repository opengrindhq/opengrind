function hasWindowWithSum(arr, k, target) {
    let first = 0;  // the only run added up in full
    for (let i = 0; i < k; i++) first += arr[i];
    if (first === target) return true;
    let window = first;
    for (let end = k; end < arr.length; end++) {
        const entering = arr[end];
        const leaving = arr[end - k];
        window += entering - leaving;
        if (window === target) return true;
    }
    return false;
}
