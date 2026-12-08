/**
 * @param {number[]} edges
 * @param {number} node1
 * @param {number} node2
 * @return {number}
 */
function closestMeetingNode(edges, node1, node2) {
    const n = edges.length;
    const from1 = new Array(n).fill(-1);
    const from2 = new Array(n).fill(-1);
    let city = node1, count = 0;
    while (city !== -1 && from1[city] === -1) {
        from1[city] = count;
        city = edges[city];
        count++;
    }
    city = node2;
    count = 0;
    while (city !== -1 && from2[city] === -1) {
        from2[city] = count;
        city = edges[city];
        count++;
    }
    let best = -1, bestLonger = 0;
    for (let i = 0; i < n; i++) {
        if (from1[i] === -1 || from2[i] === -1) continue;
        const longer = Math.max(from1[i], from2[i]);
        if (best === -1 || longer < bestLonger) {
            best = i;
            bestLonger = longer;
        }
    }
    return best;
}
