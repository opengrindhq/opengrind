/**
 * @param {number[]} destination
 * @param {number} k
 * @return {string}
 */
function kthSmallestPath(destination, k) {
    const choose = Array.from({ length: 31 }, () => new Array(31).fill(0));
    for (let i = 0; i <= 30; i++) {
        choose[i][0] = 1;
        for (let j = 1; j <= i; j++) {
            choose[i][j] = choose[i - 1][j - 1] + choose[i - 1][j];
        }
    }
    let h = destination[0], v = destination[1];
    let rest = k;
    let out = '';
    while (h + v > 0) {
        // The block: open routes with H next. After that H, h - 1 right steps and v down steps are left.
        const block = h > 0 ? choose[h - 1 + v][v] : 0;
        if (rest <= block) {
            out += 'H';
            h--;
        } else {
            rest -= block;
            out += 'V';
            v--;
        }
    }
    return out;
}
