function threeSumMulti(arr, target) {
    const n = arr.length;
    let total = 0;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            for (let k = j + 1; k < n; k++) {
                const added = arr[i] + arr[j] + arr[k];
                if (added === target) total++;
            }
        }
    }
    return total % 1000000007;
}
