/**
 * @param {number[]} a
 * @param {number[]} b
 * @return {number[]}
 */
function findThePrefixCommonArray(a, b) {
    const n = a.length;
    const inA = new Array(n + 1).fill(false);
    const inB = new Array(n + 1).fill(false);
    let common = 0;
    const result = [];
    for (let i = 0; i < n; i++) {
        const x = a[i];
        const y = b[i];
        inA[x] = true;
        inB[y] = true;
        if (x === y) {
            common++;
        } else {
            if (inB[x]) common++;
            if (inA[y]) common++;
        }
        result.push(common);
    }
    return result;
}
