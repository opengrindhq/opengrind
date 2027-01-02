function topKSimilar(ratings, edges, target, k) {
    const linked = [];
    for (const [a, b] of edges) {
        if (a === target) linked.push(b);
        else if (b === target) linked.push(a);
    }
    const ranked = [...linked].sort((x, y) => ratings[x] !== ratings[y] ? ratings[y] - ratings[x] : x - y);
    const best = ranked.slice(0, k);
    return best;
}
