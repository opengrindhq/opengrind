function countArrangement(n) {
    const perm = Array.from({ length: n }, (_, i) => i + 1);
    let count = 0;
    do {
        let beautiful = true;
        for (let pos = 1; pos <= n; pos++) {
            const v = perm[pos - 1];
            if (v % pos !== 0 && pos % v !== 0) {  // one bad position is enough
                beautiful = false;
                break;
            }
        }
        if (beautiful) count++;
    } while (nextPermutation(perm));
    return count;
}

// Turns perm into the next ordering, smallest first. Returns false after the last one.
function nextPermutation(perm) {
    let i = perm.length - 2;
    while (i >= 0 && perm[i] > perm[i + 1]) i--;
    if (i < 0) return false;
    let j = perm.length - 1;
    while (perm[j] < perm[i]) j--;
    [perm[i], perm[j]] = [perm[j], perm[i]];
    for (let a = i + 1, b = perm.length - 1; a < b; a++, b--) {
        [perm[a], perm[b]] = [perm[b], perm[a]];
    }
    return true;
}
