function maxSubsetSum(arr, k) {
    let best = 0;
    const n = arr.length;
    // Powers and division, because << and >> only work on 32 bits.
    for (let mask = 0; mask < 2 ** n; mask++) {
        let total = 0;
        for (let i = 0; i < n; i++) {
            if (Math.floor(mask / 2 ** i) % 2 === 1) total += arr[i];
        }
        if (total <= k && total > best) best = total;
    }
    return best;
}
