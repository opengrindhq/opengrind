/**
 * @param {string} bottom
 * @param {string[]} allowed
 * @return {boolean}
 */
function pyramidTransition(bottom, allowed) {
    const tops = new Map();
    for (const pattern of allowed) {
        const pair = pattern.slice(0, 2);
        if (!tops.has(pair)) tops.set(pair, []);
        tops.get(pair).push(pattern[2]);
    }
    const memo = new Map();

    const canFinish = (row) => {
        if (row.length === 1) return true;
        if (memo.has(row)) return memo.get(row);
        const result = buildAbove(row, 0, "");
        memo.set(row, result);
        return result;
    };

    const buildAbove = (row, i, above) => {
        if (i === row.length - 1) return canFinish(above);
        for (const top of tops.get(row.slice(i, i + 2)) || []) {
            if (buildAbove(row, i + 1, above + top)) return true;
        }
        return false;
    };

    return canFinish(bottom);
}
