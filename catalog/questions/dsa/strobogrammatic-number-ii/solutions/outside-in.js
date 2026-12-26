/**
 * @param {number} n
 * @return {string[]}
 */
function findStrobogrammatic(n) {
    if (n === 1) return ["0", "1", "8"];
    const outer = [["1", "1"], ["6", "9"], ["8", "8"], ["9", "6"]];
    const inner = [...outer, ["0", "0"]];
    // Each pair fills one place from the left and its turned digit from the right.
    let halves = [["", ""]];
    for (let depth = 0; depth < Math.floor(n / 2); depth++) {
        const options = depth === 0 ? outer : inner;
        const grown = [];
        for (const [left, right] of halves)
            for (const [a, b] of options) grown.push([left + a, right + b]);
        halves = grown;
    }
    const middles = n % 2 === 1 ? ["0", "1", "8"] : [""];
    const result = [];
    for (const [left, right] of halves)
        for (const middle of middles) {
            // right was filled from the end of the number, so it is read backwards here.
            result.push(left + middle + right.split("").reverse().join(""));
        }
    return result;
}
