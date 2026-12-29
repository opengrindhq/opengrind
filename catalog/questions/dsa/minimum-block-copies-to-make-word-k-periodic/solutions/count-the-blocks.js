function minBlockCopiesToMakeKPeriodic(word, k) {
    const counts = new Map();
    for (let i = 0; i < word.length; i += k) {
        const block = word.slice(i, i + k);
        const count = (counts.get(block) || 0) + 1;
        counts.set(block, count);
    }
    // Keep the blocks that hold the most common text. Every other block is overwritten once.
    let most = 0;
    for (const c of counts.values()) most = Math.max(most, c);
    const total = word.length / k;
    return total - most;
}
