function similarRgb(color) {
    let out = '#';
    for (let i = 1; i < 7; i += 2) {
        const pair = color.substring(i, i + 2);
        const v = parseInt(pair, 16);
        const raised = v + 8;
        const k = Math.floor(raised / 17);
        const near = k * 17;
        const tidy = near.toString(16).toUpperCase().padStart(2, '0');
        out += tidy;
    }
    return out;
}
