/**
 * @param {number[]} arr
 * @return {number[]}
 */
function arrayRankTransform(arr) {
    const ordered = [...arr].sort((a, b) => a - b);
    const ranks = new Map();
    for (const value of ordered) {
        if (!ranks.has(value)) {  // a repeat already has its rank
            const numbered = ranks.size;  // exactly the values smaller than this one
            const rank = 1 + numbered;
            ranks.set(value, rank);
        }
    }
    const result = [];
    for (const number of arr) {
        result.push(ranks.get(number));
    }
    return result;
}
