function minWindowSum(arr, k) {
    let first = 0;  // the only group added up in full
    for (let j = 0; j < k; j++) first += arr[j];
    let total = first;
    let best = first;
    for (let i = k; i < arr.length; i++) {
        const entering = arr[i];
        const leaving = arr[i - k];
        total += entering - leaving;
        best = Math.min(best, total);
    }
    return best;
}
