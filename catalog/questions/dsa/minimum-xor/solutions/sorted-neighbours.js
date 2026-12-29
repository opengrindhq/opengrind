function minXor(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    let best = Infinity;
    for (let i = 0; i < ordered.length - 1; i++) {
        const low = ordered[i];
        const high = ordered[i + 1];
        const value = low ^ high;
        if (value < best) {
            best = value;
        }
    }
    return best;
}
