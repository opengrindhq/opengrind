function captureForts(forts) {
    let best = 0;
    let last = -1;
    for (let i = 0; i < forts.length; i++) {
        if (forts[i] === 0) {
            continue;
        }
        if (last >= 0 && forts[last] !== forts[i]) {
            best = Math.max(best, i - last - 1);
        }
        last = i;
    }
    return best;
}
