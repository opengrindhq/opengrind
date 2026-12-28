/**
 * @param {number[][]} boxes
 * @param {number} portsCount
 * @param {number} maxBoxes
 * @param {number} maxWeight
 * @return {number}
 */
function minTrips(boxes, portsCount, maxBoxes, maxWeight) {
    const fewest = [0]; // fewest[b]: the fewest trips that deliver every box before box b
    for (let last = 0; last < boxes.length; last++) {
        let trips = 2; // out to the first port, and back from the last one
        let weight = 0;
        let best = Infinity;
        for (let first = last; first >= 0; first--) {
            weight += boxes[first][1];
            if (last - first + 1 > maxBoxes || weight > maxWeight) {
                break;
            }
            if (first < last && boxes[first][0] !== boxes[first + 1][0]) {
                trips++;
            }
            best = Math.min(best, fewest[first] + trips);
        }
        fewest.push(best);
    }
    return fewest[boxes.length];
}
