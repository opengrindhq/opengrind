function minXor(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    let best = Infinity;
    for (let i = 0; i + 1 < ordered.length; i++) {
        best = Math.min(best, ordered[i] ^ ordered[i + 1]);
    }
    return best;
}
