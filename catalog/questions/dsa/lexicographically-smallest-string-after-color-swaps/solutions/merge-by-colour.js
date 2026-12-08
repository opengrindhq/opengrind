function smallestAfterColorSwaps(s, colors) {
    const black = [], white = [];
    for (const c of s) {
        if (colors[c.charCodeAt(0) - 97] === 'B') black.push(c);
        else white.push(c);
    }
    const out = [];
    let i = 0, j = 0;
    while (i < black.length && j < white.length) {
        if (black[i] < white[j]) out.push(black[i++]);
        else out.push(white[j++]);
    }
    while (i < black.length) out.push(black[i++]);
    while (j < white.length) out.push(white[j++]);
    return out.join('');
}
