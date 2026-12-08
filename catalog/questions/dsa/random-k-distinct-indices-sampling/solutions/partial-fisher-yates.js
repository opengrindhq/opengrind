function sampleIndices(low, high) {
    const k = low + Math.floor(Math.random() * (high - low + 1));
    const pool = Array.from({length: 12}, (_, i) => i);
    for (let i = 0; i < k; i++) {
        const j = i + Math.floor(Math.random() * (12 - i));
        [pool[i], pool[j]] = [pool[j], pool[i]];
    }
    return pool.slice(0, k);
}
