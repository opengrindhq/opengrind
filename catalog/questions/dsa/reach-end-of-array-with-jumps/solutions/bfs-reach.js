function canReachEnd(cells, m) {
    const n = cells.length;
    const seen = new Array(n).fill(false);
    seen[0] = true;
    const queue = [0];
    let head = 0;
    while (head < queue.length) {
        const i = queue[head++];
        if (i === n - 1) return true;
        for (const j of [i + 1, i - 1, i + m]) {
            if (j >= 0 && j < n && cells[j] && !seen[j]) {
                seen[j] = true;
                queue.push(j);
            }
        }
    }
    return false;
}
