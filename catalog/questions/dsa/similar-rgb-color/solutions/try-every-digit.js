function similarRgb(color) {
    let out = '#';
    for (let i = 1; i < 7; i += 2) {
        const pair = color.substring(i, i + 2);
        const v = parseInt(pair, 16);
        const gaps = [];
        let best = 0;
        for (let d = 0; d < 16; d++) {
            const gap = Math.abs(v - d * 17);
            gaps.push(gap);
            if (gap < gaps[best]) best = d;
        }
        const tidy = (best * 17).toString(16).toUpperCase().padStart(2, '0');
        out += tidy;
    }
    return out;
}
