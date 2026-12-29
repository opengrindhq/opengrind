/**
 * @param {number[]} boxes
 * @param {number[]} warehouse
 * @return {number}
 */
function maxBoxes(boxes, warehouse) {
    const caps = [];
    let low = warehouse[0];
    for (const height of warehouse) {
        low = Math.min(low, height);
        caps.push(low);
    }
    caps.sort((a, b) => a - b);
    const sortedBoxes = [...boxes].sort((a, b) => a - b);
    let placed = 0;
    for (const cap of caps) {
        if (placed < sortedBoxes.length) {
            const box = sortedBoxes[placed];  // the smallest box left
            if (box <= cap) {
                placed++;
            }
        }
    }
    return placed;
}
