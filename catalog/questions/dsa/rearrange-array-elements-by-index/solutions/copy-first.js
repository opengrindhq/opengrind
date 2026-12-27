function rearrangeByIndex(arr) {
    // Keep every old value safe before anything is overwritten.
    const old = arr.slice();
    for (let i = 0; i < arr.length; i++) {
        const named = old[i];
        arr[i] = old[named];
    }
}
