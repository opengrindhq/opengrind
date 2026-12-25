function minimumCost(source, target, original, changed, cost) {
    const INF = Infinity;
    // table[i][j] is the cheapest way to turn letter i into letter j, one row for each starting letter.
    const table = [];
    for (let start = 0; start < 26; start++) {
        const dist = new Array(26).fill(INF);
        dist[start] = 0;
        // Go over every change until nothing gets cheaper. A cheapest chain has at most 25 changes.
        for (let round = 0; round < 26; round++) {
            let moved = false;
            for (let c = 0; c < original.length; c++) {
                const a = original[c].charCodeAt(0) - 97, b = changed[c].charCodeAt(0) - 97;
                if (dist[a] + cost[c] < dist[b]) {
                    dist[b] = dist[a] + cost[c];
                    moved = true;
                }
            }
            if (!moved) break;
        }
        table.push(dist);
    }
    let total = 0;
    for (let p = 0; p < source.length; p++) {
        const price = table[source.charCodeAt(p) - 97][target.charCodeAt(p) - 97];
        if (price === INF) return -1;
        total += price;
    }
    return total;
}
