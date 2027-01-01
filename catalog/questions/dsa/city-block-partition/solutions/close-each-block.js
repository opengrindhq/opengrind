function criticalBlocks(top, bottom) {
    const n = top.length;
    const openBlocks = [];  // block c of the top row is c, block c of the bottom row is n + c
    for (let c = 0; c < n; c++) if (top[c] === '.') openBlocks.push(c);
    for (let c = 0; c < n; c++) if (bottom[c] === '.') openBlocks.push(n + c);

    function findGroups(closed) {
        const left = new Array(2 * n).fill(false);  // open blocks in no group yet
        for (const block of openBlocks) left[block] = block !== closed;
        const found = [];
        for (const block of openBlocks) {
            if (!left[block]) continue;
            left[block] = false;
            const group = [block];
            for (const v of group) {  // group grows as it is read
                const c = v % n;
                for (const near of [v < n ? v + n : v - n, c > 0 ? v - 1 : v, c < n - 1 ? v + 1 : v]) {
                    if (left[near]) {
                        left[near] = false;
                        group.push(near);
                    }
                }
            }
            found.push(group);
        }
        return found;
    }

    let count = 0;
    for (const block of openBlocks) {
        const groups = findGroups(block);
        if (groups.length === 3) count++;
    }
    return count;
}
