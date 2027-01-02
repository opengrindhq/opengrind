function minRemovals(arr) {
    const seen = new Set();
    for (let i = 0; i < arr.length; i++) {
        const value = arr[i];
        seen.add(value); // adding a value that is already there changes nothing
    }
    return arr.length - seen.size;
}
