function numOfSubarrays(arr) {
    const MOD = 1000000007;
    let count = 0;
    const n = arr.length;
    for (let start = 0; start < n; start++) {
        let total = 0;
        for (let end = start; end < n; end++) {
            total += arr[end];
            if (total % 2 === 1) {
                count++;
            }
        }
    }
    return count % MOD;
}
