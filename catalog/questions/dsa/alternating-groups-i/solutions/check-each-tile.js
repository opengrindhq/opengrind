function numberOfAlternatingGroups(colors) {
    const n = colors.length;
    let count = 0;
    for (let i = 0; i < n; i++) {
        const left = colors[(i - 1 + n) % n];
        const right = colors[(i + 1) % n];
        if (colors[i] !== left && colors[i] !== right) count++;
    }
    return count;
}
