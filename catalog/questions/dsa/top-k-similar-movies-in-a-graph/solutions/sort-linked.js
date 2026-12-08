function topKSimilar(ratings, edges, target, k) {
    const linked = [];
    for (const [a, b] of edges) {
        if (a === target) linked.push(b);
        else if (b === target) linked.push(a);
    }
    linked.sort((x, y) => ratings[x] !== ratings[y] ? ratings[y] - ratings[x] : x - y);
    return linked.slice(0, k);
}
