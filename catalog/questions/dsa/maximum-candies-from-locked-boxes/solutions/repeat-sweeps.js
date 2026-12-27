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
    const opened = new Array(n).fill(false);
    for (const box of initialBoxes) hasBox[box] = true;
    let total = 0;
    let moved = true;
    while (moved) {
        const newly = []; // the boxes this sweep opens
        for (let box = 0; box < n; box++) {
            if (hasBox[box] && !opened[box] && (status[box] === 1 || hasKey[box])) {
                opened[box] = true;
                newly.push(box);
                total += candies[box];
                for (const key of keys[box]) hasKey[key] = true;
                for (const inner of containedBoxes[box]) hasBox[inner] = true;
            }
        }
        moved = newly.length > 0; // a sweep that opens nothing means no later sweep can either
    }
    return total;
}
