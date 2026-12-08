function exchangeRate(n, pairs, rates, source, target) {
    const graph = Array.from({length: n}, () => []);
    pairs.forEach(([a, b], i) => {
        graph[a].push([b, rates[i]]);
        graph[b].push([a, 1 / rates[i]]);
    });
    const amount = new Array(n).fill(-1);
    amount[source] = 1;
    const queue = [source];
    let head = 0;
    while (head < queue.length) {
        const cur = queue[head++];
        if (cur === target) return amount[cur];
        for (const [nxt, rate] of graph[cur]) {
            if (amount[nxt] < 0) {
                amount[nxt] = amount[cur] * rate;
                queue.push(nxt);
            }
        }
    }
    return -1;
}
