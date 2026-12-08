function largestElement(arr) {
    let best = arr[0];
    for (let i = 1; i < arr.length; i++) {
        if (arr[i] > best) best = arr[i];
    }
    return best;
}
