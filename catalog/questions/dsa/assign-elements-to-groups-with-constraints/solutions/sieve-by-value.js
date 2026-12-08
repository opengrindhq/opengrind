/**
 * @param {number[]} groups
 * @param {number[]} elements
 * @return {number[]}
 */
function assignElements(groups, elements) {
    let limit = 0;
    for (const g of groups) limit = Math.max(limit, g);
    const inf = elements.length;
    const first = new Array(limit + 1).fill(inf);
    const best = new Array(limit + 1).fill(inf);
    elements.forEach((e, j) => {
        if (e <= limit && first[e] === inf) first[e] = j;
    });
    for (let d = 1; d <= limit; d++) {
        if (first[d] === inf) continue;
        for (let s = d; s <= limit; s += d) best[s] = Math.min(best[s], first[d]);
    }
    return groups.map(g => (best[g] < inf ? best[g] : -1));
}
