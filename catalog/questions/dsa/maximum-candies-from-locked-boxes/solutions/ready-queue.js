/**
 * @param {number[]} status
 * @param {number[]} candies
 * @param {number[][]} keys
 * @param {number[][]} containedBoxes
 * @param {number[]} initialBoxes
 * @return {number}
 */
function maxCandies(status, candies, keys, containedBoxes, initialBoxes) {
    const n = status.length;
    const hasBox = new Array(n).fill(false);
    const hasKey = new Array(n).fill(false);
    const queued = new Array(n).fill(false);
    const queue = [];
    for (const box of initialBoxes) {
        hasBox[box] = true;
        if (status[box] === 1 && !queued[box]) {
            queued[box] = true;
            queue.push(box);
        }
    }
    let total = 0;
    for (let head = 0; head < queue.length; head++) {
        const box = queue[head];
        total += candies[box];
        for (const key of keys[box]) {
            hasKey[key] = true;
            if (hasBox[key] && !queued[key]) {
                queued[key] = true;
                queue.push(key);
            }
        }
        for (const inner of containedBoxes[box]) {
            hasBox[inner] = true;
            if ((status[inner] === 1 || hasKey[inner]) && !queued[inner]) {
                queued[inner] = true;
                queue.push(inner);
            }
        }
    }
    return total;
}
