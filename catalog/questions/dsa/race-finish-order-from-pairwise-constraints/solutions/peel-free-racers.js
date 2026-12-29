function finishOrder(n, pairs) {
    const behind = Array.from({length: n}, () => []);
    const ahead = new Array(n).fill(0);
    for (const [a, b] of pairs) {
        behind[a].push(b);
        ahead[b]++;
    }
    const free = [];
    for (let i = 0; i < n; i++) if (ahead[i] === 0) free.push(i);
    let forced = true;
    const order = [];
    while (free.length > 0) {
        if (free.length > 1) forced = false;
        const racer = free.pop();
        order.push(racer);
        for (const later of behind[racer]) {
            if (--ahead[later] === 0) free.push(later);
        }
    }
    if (order.length < n) return [0, -1, -1];
    if (!forced) return [2, -1, -1];
    return [1, order[0], order[order.length - 1]];
}
