/**
 * @param {number} n
 * @param {number} k
 * @return {string}
 */
function crackSafe(n, k) {
    let nodes = 1;
    for (let i = 0; i < n - 1; i++) nodes *= k;
    const nextDigit = new Array(nodes).fill(0);
    const path = [[0, -1]];
    const out = [];
    while (path.length > 0) {
        const v = path[path.length - 1][0];
        if (nextDigit[v] < k) {
            const d = nextDigit[v]++;
            path.push([(v * k + d) % nodes, d]);
        } else {
            const d = path.pop()[1];
            if (d >= 0) out.push(String(d));
        }
    }
    out.reverse();
    return "0".repeat(n - 1) + out.join("");
}
