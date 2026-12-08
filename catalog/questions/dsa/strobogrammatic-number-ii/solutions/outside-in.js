/**
 * @param {number} n
 * @return {string[]}
 */
function findStrobogrammatic(n) {
    if (n === 1) return ["0", "1", "8"];
    const outer = [["1", "1"], ["6", "9"], ["8", "8"], ["9", "6"]];
    const inner = [...outer, ["0", "0"]];
    let halves = [["", ""]];
    for (let depth = 0; depth < Math.floor(n / 2); depth++) {
        const options = depth === 0 ? outer : inner;
        const next = [];
        for (const [left, right] of halves)
            for (const [a, b] of options) next.push([left + a, right + b]);
        halves = next;
    }
    const middles = n % 2 === 1 ? ["0", "1", "8"] : [""];
    const result = [];
    for (const [left, right] of halves)
        for (const m of middles) result.push(left + m + right.split("").reverse().join(""));
    return result;
}
