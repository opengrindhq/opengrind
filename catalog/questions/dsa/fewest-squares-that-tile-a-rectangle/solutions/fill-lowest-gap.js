/**
 * @param {number} n
 * @param {number} m
 * @return {number}
 */
function tilingRectangle(n, m) {
    const height = new Array(m).fill(0);
    let best = n * m + 1;

    function search(count) {
        if (count >= best) {
            return;
        }
        let x = 0;
        for (let c = 1; c < m; c++) {
            if (height[c] < height[x]) {
                x = c;
            }
        }
        const y = height[x];
        if (y === n) {
            best = count;
            return;
        }
        let run = 0;
        while (x + run < m && height[x + run] === y) {
            run++;
        }
        for (let side = Math.min(run, n - y); side >= 1; side--) {
            for (let c = x; c < x + side; c++) height[c] += side;
            search(count + 1);
            for (let c = x; c < x + side; c++) height[c] -= side;
        }
    }

    search(0);
    return best;
}
