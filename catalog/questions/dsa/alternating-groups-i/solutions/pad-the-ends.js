function numberOfAlternatingGroups(colors) {
    const n = colors.length;
    const padded = [colors[n - 1], ...colors, colors[0]];
    let count = 0;
    for (let p = 1; p <= n; p++) {
        const left = padded[p - 1];
        const middle = padded[p];
        const right = padded[p + 1];
        if (middle !== left && middle !== right) count++;
    }
    return count;
}
