function minBlockCopiesToMakeKPeriodic(word, k) {
    const counts = new Map();
    for (let i = 0; i < word.length; i += k) {
        const block = word.slice(i, i + k);
        counts.set(block, (counts.get(block) || 0) + 1);
    }
    let most = 0;
    for (const c of counts.values()) most = Math.max(most, c);
    return word.length / k - most;
}
