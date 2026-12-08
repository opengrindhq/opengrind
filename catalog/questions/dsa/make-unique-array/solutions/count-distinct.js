function minRemovals(arr) {
    return arr.length - new Set(arr).size;
}
