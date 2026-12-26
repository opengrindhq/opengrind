function peakIndexInMountainArray(arr) {
    const n = arr.length;
    for (let i = 0; i < n; i++) {
        // Each check stops at the first pair that breaks it.
        let rising = true, falling = true;
        for (let j = 0; j < i && rising; j++) rising = arr[j] < arr[j + 1];
        for (let j = i; j < n - 1 && falling; j++) falling = arr[j] > arr[j + 1];
        if (rising && falling) return i;
    }
    return -1;
}
