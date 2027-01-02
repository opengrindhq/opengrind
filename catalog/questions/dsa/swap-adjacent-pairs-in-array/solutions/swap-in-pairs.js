function swapAdjacentPairs(arr) {
    const stop = arr.length - 1;
    for (let i = 0; i < stop; i += 2) {
        [arr[i], arr[i + 1]] = [arr[i + 1], arr[i]];
    }
    return arr;
}
