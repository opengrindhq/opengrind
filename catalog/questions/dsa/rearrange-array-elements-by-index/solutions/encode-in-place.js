function rearrangeByIndex(arr) {
    const n = arr.length;
    for (let i = 0; i < n; i++) {
        arr[i] += (arr[arr[i]] % n) * n;
    }
    for (let i = 0; i < n; i++) {
        arr[i] = Math.floor(arr[i] / n);
    }
}
