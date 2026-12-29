function maxA(n) {
    const best = new Array(n + 1).fill(0); // best[p]: the most A's after p presses
    for (let presses = 1; presses <= n; presses++) {
        best[presses] = best[presses - 1] + 1; // one more A
        for (let start = 1; start <= presses - 3; start++) {
            const kept = best[start];
            const copies = presses - start - 1; // the text already there, plus one for each paste
            const made = kept * copies;
            best[presses] = Math.max(best[presses], made);
        }
    }
    return best[n];
}
