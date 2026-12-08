function sortByDistance(arr, m) {
    return arr.slice().sort((a, b) => Math.abs(a - m) - Math.abs(b - m));
}
