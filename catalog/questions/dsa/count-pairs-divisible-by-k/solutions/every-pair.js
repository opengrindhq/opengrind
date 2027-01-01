function countPairs(arr, k) {
    let total = 0;
    const n = arr.length;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const pairSum = arr[i] + arr[j];
            const over = pairSum % k; // how far the sum is past a multiple of k
            if (over === 0) {
                total++;
            }
        }
    }
    return total;
}
