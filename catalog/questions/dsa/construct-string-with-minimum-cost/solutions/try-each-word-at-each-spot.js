function minimumCost(target, words, costs) {
    const n = target.length;
    const best = new Array(n + 1).fill(Infinity); // best[i] is the cheapest cost of building the first i letters
    best[0] = 0;
    for (let start = 0; start < n; start++) {
        if (best[start] === Infinity) continue;
        for (let w = 0; w < words.length; w++) {
            const end = start + words[w].length;
            const total = best[start] + costs[w];
            if (end <= n && total < best[end] && target.startsWith(words[w], start)) {
                best[end] = total;
            }
        }
    }
    return best[n] === Infinity ? -1 : best[n];
}
