/**
 * @param {number[]} edges
 * @param {number} node1
 * @param {number} node2
 * @return {number}
 */
function closestMeetingNode(edges, node1, node2) {
    const n = edges.length;

    // Roads from start to goal, or -1 when the walk never reaches goal.
    function roadsTo(start, goal) {
        let city = start;
        for (let count = 0; count < n; count++) {
            if (city === goal) return count;
            city = edges[city];
            if (city === -1) break;
        }
        return -1;
    }

    let best = -1, bestLonger = 0;
    for (let city = 0; city < n; city++) {
        const a = roadsTo(node1, city);
        const b = roadsTo(node2, city);
        if (a === -1 || b === -1) continue;
        const longer = Math.max(a, b);
        if (best === -1 || longer < bestLonger) {
            best = city;
            bestLonger = longer;
        }
    }
    return best;
}
