function canReachEnd(cells, m) {
    const n = cells.length;
    const seen = new Array(n).fill(false);
    seen[0] = true;
    const waiting = [0];
    let head = 0;
    while (head < waiting.length) {
        const i = waiting[head++];
        if (i === n - 1) return true;
        const right = i + 1;
        const left = i - 1;
        const jump = i + m;
        for (const j of [right, left, jump]) {
            if (j >= 0 && j < n && cells[j] && !seen[j]) {
                seen[j] = true;
                waiting.push(j);
            }
        }
    }
    return false;
}
