/**
 * @param {number[]} colors
 * @param {number[][]} queries
 * @return {number[]}
 */
function numberOfAlternatingGroups(colors, queries) {
    const n = colors.length;
    const col = colors.slice();
    const answers = [];
    for (const q of queries) {
        if (q[0] === 2) {
            col[q[1]] = q[2];
            continue;
        }
        const size = q[1];
        // differs[p] is 1 when tile p and the tile after it have different colours.
        const differs = col.map((color, p) => (color !== col[(p + 1) % n] ? 1 : 0));
        // A group of `size` tiles starting at `start` alternates when its size - 1 pairs all differ.
        let window = 0;
        for (let t = 0; t < size - 1; t++) window += differs[t];
        let count = 0;
        for (let start = 0; start < n; start++) {
            if (window === size - 1) count++;
            window += differs[(start + size - 1) % n] - differs[start];
        }
        answers.push(count);
    }
    return answers;
}
