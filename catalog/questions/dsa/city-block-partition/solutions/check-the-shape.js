function criticalBlocks(top, bottom) {
    const rows = [top, bottom];
    let count = 0;
    for (let c = 1; c < top.length - 1; c++) {
        for (let r = 0; r < 2; r++) {
            const own = rows[r].startsWith('...', c - 1);  // the block and its two side neighbours
            const facing = rows[1 - r].startsWith('x.x', c - 1);  // the three blocks across from them
            if (own && facing) count++;
        }
    }
    return count;
}
