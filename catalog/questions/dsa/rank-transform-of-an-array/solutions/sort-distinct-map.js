/**
 * @param {number[]} arr
 * @return {number[]}
 */
function arrayRankTransform(arr) {
    const sorted = [...arr].sort((a, b) => a - b);
    const ranks = new Map();
    for (const value of sorted) {
        if (!ranks.has(value)) {
            ranks.set(value, ranks.size + 1);
        }
    }
    return arr.map((value) => ranks.get(value));
}
