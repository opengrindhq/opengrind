function maxJumps(arr, d) {
    const n = arr.length;
    const order = arr.map((_, i) => i).sort((a, b) => arr[a] - arr[b]);
    const best = new Array(n).fill(1);
    for (const i of order) {
        for (const step of [1, -1]) {
            for (let x = 1; x <= d; x++) {
                const j = i + step * x;
                if (j < 0 || j >= n || arr[j] >= arr[i]) {
                    break;
                }
                best[i] = Math.max(best[i], 1 + best[j]);
            }
        }
    }
    return Math.max(...best);
}
