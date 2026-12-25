function countEqualSubarrays(arr) {
    const n = arr.length;
    let count = 0;
    for (let start = 0; start < n; start++) {
        for (let end = start; end < n; end++) {
            let ones = 0;
            for (let i = start; i <= end; i++) ones += arr[i];
            const length = end - start + 1;
            if (ones * 2 === length) count++;
        }
    }
    return count;
}
