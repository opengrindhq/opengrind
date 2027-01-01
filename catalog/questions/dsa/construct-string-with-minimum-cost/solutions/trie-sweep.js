function minimumCost(target, words, costs) {
    // Prefix tree of the words. Node 0 is the root; cost[node] is the cheapest word ending there, or Infinity.
    const children = [new Map()];
    const cost = [Infinity];
    for (let w = 0; w < words.length; w++) {
        let node = 0;
        for (const ch of words[w]) {
            if (!children[node].has(ch)) {
                children[node].set(ch, children.length);
                children.push(new Map());
                cost.push(Infinity);
            }
            node = children[node].get(ch);
        }
        cost[node] = Math.min(cost[node], costs[w]);
    }

    const n = target.length;
    const best = new Array(n + 1).fill(Infinity); // best[i] is the cheapest cost of building the first i letters
    best[0] = 0;
    for (let start = 0; start < n; start++) {
        if (best[start] === Infinity) continue;
        let node = 0;
        for (let end = start + 1; end <= n; end++) {
            node = children[node].get(target[end - 1]);
            if (node === undefined) break;
            const total = best[start] + cost[node];
            if (total < best[end]) best[end] = total;
        }
    }
    return best[n] === Infinity ? -1 : best[n];
}
