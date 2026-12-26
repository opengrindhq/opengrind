function numOfSubarrays(arr) {
    const MOD = 1000000007;
    let count = 0;
    const n = arr.length;
    for (let start = 0; start < n; start++) {
        for (let end = start; end < n; end++) {
            let total = 0;
            for (let i = start; i <= end; i++) {
                total += arr[i];
            }
            if (total % 2 === 1) {
                count++;
            }
        }
    }
    return count % MOD;
}
