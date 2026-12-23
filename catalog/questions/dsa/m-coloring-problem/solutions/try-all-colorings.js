/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number} m
 * @return {boolean}
 */
function canColor(n, edges, m) {
    const color = new Array(n).fill(0); // color[v] is the color of vertex v
    while (true) {
        const clash = edges.some(([a, b]) => color[a] === color[b]);
        if (!clash) return true;
        // The next coloring: count up, with the last vertex changing fastest.
        let v = n - 1;
        while (v >= 0 && color[v] === m - 1) color[v--] = 0;
        if (v < 0) return false;
        color[v]++;
    }
}
