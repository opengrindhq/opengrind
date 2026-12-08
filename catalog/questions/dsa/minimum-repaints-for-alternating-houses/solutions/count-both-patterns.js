function minRepaints(color) {
    let mismatches = 0;
    for (let i = 0; i < color.length; i++) {
        if (color[i] !== i % 2) mismatches++;
    }
    return Math.min(mismatches, color.length - mismatches);
}
