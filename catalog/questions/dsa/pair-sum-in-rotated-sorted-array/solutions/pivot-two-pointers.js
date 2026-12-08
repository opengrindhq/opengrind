function hasPairWithSum(arr, k) {
    const n = arr.length;
    let p = 0;
    for (let i = 1; i < n; i++) {
        if (arr[i] < arr[p]) p = i;
    }
    let lo = 0, hi = n - 1;
    while (lo < hi) {
        const s = arr[(p + lo) % n] + arr[(p + hi) % n];
        if (s === k) return true;
        if (s < k) lo++;
        else hi--;
    }
    return false;
}
