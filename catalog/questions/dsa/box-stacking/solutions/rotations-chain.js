/**
 * @param {number[]} height
 * @param {number[]} width
 * @param {number[]} length
 * @return {number}
 */
function tallestStack(height, width, length) {
    const items = [];
    for (let i = 0; i < height.length; i++) {
        const d = [height[i], width[i], length[i]].sort((a, b) => a - b);
        items.push([d[0], d[1], d[2]]);
        items.push([d[0], d[2], d[1]]);
        items.push([d[1], d[2], d[0]]);
    }
    items.sort((x, y) => (x[0] !== y[0] ? y[0] - x[0] : y[1] - x[1]));
    const m = items.length;
    const best = new Array(m).fill(0);
    let ans = 0;
    for (let i = 0; i < m; i++) {
        let under = 0;
        for (let j = 0; j < i; j++) {
            if (items[j][0] > items[i][0] && items[j][1] > items[i][1]) {
                under = Math.max(under, best[j]);
            }
        }
        best[i] = under + items[i][2];
        ans = Math.max(ans, best[i]);
    }
    return ans;
}
