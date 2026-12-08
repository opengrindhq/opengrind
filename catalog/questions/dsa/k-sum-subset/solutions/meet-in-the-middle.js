function maxSubsetSum(arr, k) {
    const half = Math.floor(arr.length / 2);
    const left = subsetSums(arr, 0, half, k);
    const right = subsetSums(arr, half, arr.length, k);
    let best = 0;
    let j = right.length - 1;
    for (const a of left) {
        while (j >= 0 && a + right[j] > k) j--;
        if (j < 0) break;
        best = Math.max(best, a + right[j]);
    }
    return best;
}

function subsetSums(arr, from, to, k) {
    const out = [0];
    for (let i = from; i < to; i++) {
        const count = out.length;
        for (let t = 0; t < count; t++) {
            const s = out[t] + arr[i];
            if (s <= k) out.push(s);
        }
    }
    return out.sort((x, y) => x - y);
}
