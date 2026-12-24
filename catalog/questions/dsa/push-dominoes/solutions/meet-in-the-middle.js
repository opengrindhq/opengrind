/**
 * @param {string} dominoes
 * @return {string}
 */
function pushDominoes(dominoes) {
    // An added push at each end, facing out, so every stretch has two ends and nothing extra falls.
    const cells = ("L" + dominoes + "R").split("");
    let last = 0;  // position of the last push seen, the added one included
    for (let i = 1; i < cells.length; i++) {
        if (cells[i] === ".") continue;
        const left = cells[last], right = cells[i];
        const gap = i - last - 1;
        if (left === right) {
            for (let k = last + 1; k < i; k++) cells[k] = left;
        } else if (left === "R" && right === "L") {
            // The two waves meet in the middle; an odd middle domino stays standing.
            const half = Math.floor(gap / 2);
            for (let k = 0; k < half; k++) {
                cells[last + 1 + k] = "R";
                cells[i - 1 - k] = "L";
            }
        }
        last = i;
    }
    return cells.slice(1, -1).join("");
}
