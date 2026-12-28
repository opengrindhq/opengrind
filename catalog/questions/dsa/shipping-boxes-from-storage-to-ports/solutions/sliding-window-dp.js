/**
 * @param {number[][]} boxes
 * @param {number} portsCount
 * @param {number} maxBoxes
 * @param {number} maxWeight
 * @return {number}
 */
function minTrips(boxes, portsCount, maxBoxes, maxWeight) {
    const n = boxes.length;
    const weightBefore = [0]; // weightBefore[b]: the weight of every box before box b
    const changes = [0]; // changes[b]: how many times the port changes from box 0 to box b
    for (let b = 0; b < n; b++) {
        weightBefore.push(weightBefore[b] + boxes[b][1]);
        if (b > 0) {
            changes.push(changes[b - 1] + (boxes[b][0] !== boxes[b - 1][0] ? 1 : 0));
        }
    }
    const fewest = [0]; // fewest[b]: the fewest trips that deliver every box before box b
    const price = []; // price[b]: what starting a load at box b costs, before the part every start pays
    const starts = []; // the starts still worth using, from head on, their prices rising
    let head = 0;
    let earliest = 0;
    for (let last = 0; last < n; last++) {
        price.push(fewest[last] - changes[last]);
        while (starts.length > head && price[starts[starts.length - 1]] >= price[last]) {
            starts.pop(); // no cheaper than box last, and it stops fitting sooner
        }
        starts.push(last);
        while (last - earliest + 1 > maxBoxes || weightBefore[last + 1] - weightBefore[earliest] > maxWeight) {
            earliest++;
        }
        while (starts[head] < earliest) {
            head++; // a load from here is over a limit, now and for every later box
        }
        const start = starts[head];
        fewest.push(price[start] + changes[last] + 2);
    }
    return fewest[n];
}
