function maxSubsetSum(arr, k) {
    const half = Math.floor(arr.length / 2);
    const left = subsetSums(arr, 0, half, k);
    const right = subsetSums(arr, half, arr.length, k);
    let best = 0;
    let j = right.length - 1;
    for (const a of left) {
        // Too big with a is too big with every later left sum, so j never moves back up.
        while (j >= 0 && a + right[j] > k) j--;
        if (j < 0) break;
        const total = a + right[j];
        best = Math.max(best, total);
    }
    return best;
}

function subsetSums(arr, from, to, k) {
    const sums = [0];
    for (let i = from; i < to; i++) {
        const count = sums.length;
        for (let t = 0; t < count; t++) {
            const withX = sums[t] + arr[i];
            if (withX <= k) sums.push(withX);
        }
    }
    return sums.sort((x, y) => x - y);
}
