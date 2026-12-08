function maximumDetonation(bombs) {
    const n = bombs.length;
    let best = 0;
    for (let start = 0; start < n; start++) {
        const seen = new Array(n).fill(false);
        const queue = [start];
        seen[start] = true;
        let count = 0;
        for (let head = 0; head < queue.length; head++) {
            const i = queue[head];
            count++;
            for (let j = 0; j < n; j++) {
                if (seen[j]) continue;
                const dx = bombs[i][0] - bombs[j][0];
                const dy = bombs[i][1] - bombs[j][1];
                const r = bombs[i][2];
                if (dx * dx + dy * dy <= r * r) {
                    seen[j] = true;
                    queue.push(j);
                }
            }
        }
        best = Math.max(best, count);
    }
    return best;
}
