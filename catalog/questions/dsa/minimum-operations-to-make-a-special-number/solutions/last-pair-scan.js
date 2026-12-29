function minimumOperations(num) {
    const n = num.length;
    let best = n;  // delete every digit: nothing is left, which reads as 0
    if (num.includes("0")) {
        best = n - 1;  // keep a single 0
    }
    for (const pair of ["00", "25", "50", "75"]) {
        const tail = num.lastIndexOf(pair[1]);
        if (tail <= 0) continue;
        const head = num.lastIndexOf(pair[0], tail - 1);
        if (head === -1) continue;
        // Keep everything before head, then the pair itself.
        const cost = n - 2 - head;
        best = Math.min(best, cost);
    }
    return best;
}
