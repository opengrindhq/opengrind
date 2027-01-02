function countDistributions(n) {
    let count = 0;
    for (let a = 1; a < n; a++) {
        for (let b = 1; b < n - a; b++) {
            const c = n - a - b;
            const top = Math.max(a, b, c);
            let holders = 0;
            if (a === top) holders++;
            if (b === top) holders++;
            if (c === top) holders++;
            if (holders === 1) count++;
        }
    }
    return count;
}
