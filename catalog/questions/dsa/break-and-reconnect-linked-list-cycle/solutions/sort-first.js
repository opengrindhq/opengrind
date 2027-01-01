function relinkCycle(values, entry) {
    const ref = values[entry];
    const ordered = [...values].sort((a, b) => a - b);
    let best = -1;
    for (let i = 0; i < ordered.length; i++) {
        const v = ordered[i];
        if (v > ref) {
            best = values.indexOf(v);
            break;
        }
    }
    return best;
}
