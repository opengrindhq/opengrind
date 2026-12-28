function hasPairWithSum(arr, k) {
    const n = arr.length;
    // Read from the smallest value, wrapping past the end, and arr is in sorted order.
    let start = 0;
    for (let i = 1; i < n; i++) {
        if (arr[i] < arr[start]) start = i;
    }
    // lo and hi count steps from start; the modulo turns them into positions in arr.
    let lo = 0, hi = n - 1;
    while (lo < hi) {
        const lowPos = (start + lo) % n;
        const highPos = (start + hi) % n;
        const low = arr[lowPos], high = arr[highPos];
        const total = low + high;
        if (total === k) return true;
        if (total < k) lo++;
        else hi--;
    }
    return false;
}
