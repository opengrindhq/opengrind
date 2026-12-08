function similarRgb(color) {
    let out = '#';
    for (let i = 1; i < 7; i += 2) {
        const v = parseInt(color.substring(i, i + 2), 16);
        const k = Math.floor((v + 8) / 17);
        out += (k * 17).toString(16).toUpperCase().padStart(2, '0');
    }
    return out;
}
