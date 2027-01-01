/**
 * @param {number[]} groups
 * @param {number[]} elements
 * @return {number[]}
 */
function assignElements(groups, elements) {
    let limit = 0;
    for (const g of groups) limit = Math.max(limit, g);
    // inf is one past the last index, so it means "no element"
    const inf = elements.length;
    // first[v]: the smallest index of an element with value v
    const first = new Array(limit + 1).fill(inf);
    // best[s]: the smallest index of an element that divides group size s
    const best = new Array(limit + 1).fill(inf);
    elements.forEach((e, j) => {
        if (e <= limit && first[e] === inf) first[e] = j;
    });
    for (let d = 1; d <= limit; d++) {
        const index = first[d];
        if (index === inf) continue;
        for (let s = d; s <= limit; s += d) best[s] = Math.min(best[s], index);
    }
    return groups.map(g => (best[g] < inf ? best[g] : -1));
}
