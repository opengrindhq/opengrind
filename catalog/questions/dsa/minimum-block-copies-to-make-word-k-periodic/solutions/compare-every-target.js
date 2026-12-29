function minBlockCopiesToMakeKPeriodic(word, k) {
    const blocks = [];
    for (let i = 0; i < word.length; i += k) {
        blocks.push(word.slice(i, i + k));
    }
    let best = blocks.length;
    for (const target of blocks) {
        // One copy for each block that does not hold the target text yet.
        let cost = 0;
        for (const block of blocks) {
            if (block !== target) cost++;
        }
        best = Math.min(best, cost);
    }
    return best;
}
