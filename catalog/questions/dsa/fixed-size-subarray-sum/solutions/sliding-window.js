function hasWindowWithSum(arr, k, target) {
    let window = 0;
    for (let i = 0; i < k; i++) window += arr[i];
    if (window === target) return true;
    for (let end = k; end < arr.length; end++) {
        window += arr[end] - arr[end - k];
        if (window === target) return true;
    }
    return false;
}
