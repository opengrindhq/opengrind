function relinkCycle(values, entry) {
    const ref = values[entry];
    let best = -1;
    for (let i = 0; i < values.length; i++) {
        if (values[i] > ref && (best === -1 || values[i] < values[best])) {
            best = i;
        }
    }
    return best;
}
