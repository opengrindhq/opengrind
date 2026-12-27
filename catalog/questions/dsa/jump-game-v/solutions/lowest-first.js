function maxJumps(arr, d) {
    const n = arr.length;
    const order = arr.map((_, i) => i).sort((a, b) => arr[a] - arr[b]);
    const best = new Array(n).fill(0);
    for (const i of order) {
        const first = Math.max(0, i - d);
        const last = Math.min(n - 1, i + d);
        const landings = [];
        for (let j = i + 1; j <= last && arr[j] < arr[i]; j++) {
            landings.push(j);
        }
        for (let j = i - 1; j >= first && arr[j] < arr[i]; j--) {
            landings.push(j);
        }
        let longest = 0;
        for (const spot of landings) {
            longest = Math.max(longest, best[spot]);
        }
        best[i] = 1 + longest;
    }
    return Math.max(...best);
}
