function findSpecialInteger(arr) {
    // The answer has more than a quarter of the places, so its run fills at least this many side by side.
    const size = Math.floor(arr.length / 4) + 1;
    for (let i = 0; i + size <= arr.length; i++) {
        const last = i + size - 1;
        if (arr[i] === arr[last]) return arr[i];
    }
    return -1;
}
