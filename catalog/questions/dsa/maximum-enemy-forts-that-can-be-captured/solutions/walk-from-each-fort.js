function captureForts(forts) {
    const n = forts.length;
    let best = 0;
    for (let i = 0; i < n; i++) {
        if (forts[i] !== 1) {
            continue;
        }
        for (let step = -1; step <= 1; step += 2) {
            let j = i + step;
            while (j >= 0 && j < n && forts[j] === 0) {
                j += step;
            }
            const low = Math.min(i, j);
            const high = Math.max(i, j);
            const passed = high - low - 1;
            let captured = 0;
            if (j >= 0 && j < n && forts[j] === -1) {
                captured = passed;
            }
            best = Math.max(best, captured);
        }
    }
    return best;
}
