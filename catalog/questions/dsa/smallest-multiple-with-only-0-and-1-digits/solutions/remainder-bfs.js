function smallestBinaryMultiple(n) {
    const start = 1 % n;
    const parent = new Array(n).fill(-1);
    const digit = new Array(n).fill('0');
    const seen = new Array(n).fill(false);
    const queue = [start];
    let head = 0;
    seen[start] = true;
    digit[start] = '1';
    while (!seen[0]) {
        const r = queue[head++];
        for (let d = 0; d <= 1; d++) {
            const value = 10 * r + d;
            const nr = value % n;
            if (!seen[nr]) {
                seen[nr] = true;
                parent[nr] = r;
                digit[nr] = String(d);
                queue.push(nr);
            }
        }
    }
    let out = '';
    for (let r = 0; r !== -1; r = parent[r]) {
        out = digit[r] + out;
    }
    return out;
}
