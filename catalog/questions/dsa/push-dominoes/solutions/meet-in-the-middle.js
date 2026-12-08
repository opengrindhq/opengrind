/**
 * @param {string} dominoes
 * @return {string}
 */
function pushDominoes(dominoes) {
    // Sentinels: a left push before the line and a right push after it.
    const cells = ("L" + dominoes + "R").split("");
    let last = 0;  // position of the last pushed domino, or of a sentinel
    for (let i = 1; i < cells.length; i++) {
        if (cells[i] === ".") continue;
        const left = cells[last], right = cells[i];
        const gap = i - last - 1;
        if (left === right) {
            for (let k = last + 1; k < i; k++) cells[k] = left;
        } else if (left === "R" && right === "L") {
            // The two waves meet in the middle; an odd middle domino stays standing.
            for (let k = 0; k < Math.floor(gap / 2); k++) {
                cells[last + 1 + k] = "R";
                cells[i - 1 - k] = "L";
            }
        }
        last = i;
    }
    return cells.slice(1, -1).join("");
}
