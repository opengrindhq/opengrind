function exchangeRate(n, pairs, rates, source, target) {
    const graph = Array.from({length: n}, () => []);
    pairs.forEach(([a, b], i) => {
        const back = 1 / rates[i];
        graph[a].push([b, rates[i]]);
        graph[b].push([a, back]);
    });
    const amount = new Array(n).fill(-1);
    amount[source] = 1;
    const queue = [source];
    let head = 0;
    while (head < queue.length) {
        const cur = queue[head++];
        if (cur === target) return amount[cur];
        for (const [nxt, buys] of graph[cur]) {
            const bought = amount[cur] * buys;
            if (amount[nxt] < 0) {
                amount[nxt] = bought;
                queue.push(nxt);
            }
        }
    }
    return -1;
}
