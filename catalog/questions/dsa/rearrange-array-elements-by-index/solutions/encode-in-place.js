function rearrangeByIndex(arr) {
    const n = arr.length;
    // Each slot becomes its old value plus n times its new value.
    for (let i = 0; i < n; i++) {
        const named = arr[i];
        // The remainder by n is the old value, even in a slot that has already changed.
        const newValue = arr[named] % n;
        const both = named + n * newValue;
        arr[i] = both;
    }
    // Dividing by n drops the old value and leaves the new one.
    for (let i = 0; i < n; i++) {
        arr[i] = Math.floor(arr[i] / n);
    }
}
