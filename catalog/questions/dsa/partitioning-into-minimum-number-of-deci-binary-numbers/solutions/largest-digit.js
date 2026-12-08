function minPartitions(n) {
    let best = 0;
    for (let i = 0; i < n.length; i++) {
        best = Math.max(best, n.charCodeAt(i) - 48);
    }
    return best;
}
