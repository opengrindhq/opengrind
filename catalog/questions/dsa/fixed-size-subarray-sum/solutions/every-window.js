function hasWindowWithSum(arr, k, target) {
    for (let start = 0; start + k <= arr.length; start++) {
        let total = 0;  // every number of this run, from scratch
        for (let i = start; i < start + k; i++) total += arr[i];
        if (total === target) return true;
    }
    return false;
}
