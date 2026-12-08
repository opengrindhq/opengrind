function jumpingNumbers(n) {
    const result = [];
    const queue = [];
    for (let d = 0; d <= 9; d++) queue.push(d);
    let head = 0;
    while (head < queue.length) {
        const x = queue[head++];
        if (x > n) break;
        result.push(x);
        if (x === 0) continue;
        const last = x % 10;
        for (let d = last - 1; d <= last + 1; d += 2) {
            if (d < 0 || d > 9) continue;
            const child = x * 10 + d;
            if (child <= n) queue.push(child);
        }
    }
    return result;
}
