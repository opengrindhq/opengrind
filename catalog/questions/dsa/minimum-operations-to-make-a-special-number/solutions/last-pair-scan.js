function minimumOperations(num) {
    const n = num.length;
    let best = n;  // delete every digit: nothing is left, which reads as 0
    if (num.includes("0")) {
        best = n - 1;  // keep a single 0
    }
    for (const ending of ["00", "25", "50", "75"]) {
        const tail = num.lastIndexOf(ending[1]);
        if (tail <= 0) continue;
        const head = num.lastIndexOf(ending[0], tail - 1);
        if (head < 0) continue;
        best = Math.min(best, n - 2 - head);
    }
    return best;
}
