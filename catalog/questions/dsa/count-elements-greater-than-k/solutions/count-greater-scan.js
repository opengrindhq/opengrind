function countGreater(counts, k) {
    let total = 0;
    for (const c of counts) {
        if (c > k) total++;
    }
    return total;
}
