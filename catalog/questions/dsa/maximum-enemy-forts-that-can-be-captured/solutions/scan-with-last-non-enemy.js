function captureForts(forts) {
    let best = 0;
    let last = -1;
    for (let i = 0; i < forts.length; i++) {
        if (forts[i] === 0) {
            continue;
        }
        if (last >= 0) {
            const gap = i - last - 1;
            let captured = 0;
            if (forts[last] !== forts[i]) {
                captured = gap;
            }
            best = Math.max(best, captured);
        }
        last = i;
    }
    return best;
}
