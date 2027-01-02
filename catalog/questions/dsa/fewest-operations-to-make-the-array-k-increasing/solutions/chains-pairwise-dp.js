function kIncreasing(arr, k) {
    const n = arr.length;
    const best = new Array(n).fill(0);  // best[i]: the most values kept in i's chain, when arr[i] is the last one kept
    let kept = 0;
    for (let start = 0; start < k; start++) {
        let longest = 0;
        for (let i = start; i < n; i += k) {
            let before = 0;
            for (let j = start; j < i; j += k) {
                if (arr[j] <= arr[i] && best[j] > before) before = best[j];
            }
            best[i] = before + 1;
            if (before + 1 > longest) longest = before + 1;
        }
        kept += longest;
    }
    return n - kept;
}
