/**
 * @param {number[]} edges
 * @param {number} node1
 * @param {number} node2
 * @return {number}
 */
function closestMeetingNode(edges, node1, node2) {
    const n = edges.length;

    // Writes the roads from start to each city it reaches. The others keep -1.
    function recordTrips(start, trips) {
        let city = start, count = 0;
        while (city !== -1 && trips[city] === -1) {
            trips[city] = count;
            city = edges[city];
            count++;
        }
    }

    const from1 = new Array(n).fill(-1);
    const from2 = new Array(n).fill(-1);
    recordTrips(node1, from1);
    recordTrips(node2, from2);
    let best = -1, bestLonger = 0;
    for (let city = 0; city < n; city++) {
        if (from1[city] === -1 || from2[city] === -1) continue;
        const longer = Math.max(from1[city], from2[city]);
        // Strictly smaller only, so a tie keeps the city with the smaller number.
        if (best === -1 || longer < bestLonger) {
            best = city;
            bestLonger = longer;
        }
    }
    return best;
}
