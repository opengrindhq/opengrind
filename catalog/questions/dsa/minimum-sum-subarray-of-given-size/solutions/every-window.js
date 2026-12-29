function minWindowSum(arr, k) {
    let best = Infinity;
    for (let start = 0; start + k <= arr.length; start++) {
        let total = 0;  // every value of this group, from scratch
        for (let j = start; j < start + k; j++) total += arr[j];
        best = Math.min(best, total);
    }
    return best;
}
