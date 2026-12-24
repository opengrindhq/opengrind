function customSortString(order, s) {
    const rank = new Map();
    for (let i = 0; i < order.length; i++) rank.set(order[i], i);
    const last = order.length;
    const ranked = [];
    for (const ch of s) {
        // A letter that order never mentions ranks after every letter it does.
        const r = rank.has(ch) ? rank.get(ch) : last;
        ranked.push([r, ch]);
    }
    const byRank = [...ranked].sort((a, b) => a[0] - b[0]);
    return byRank.map((pair) => pair[1]).join("");
}
