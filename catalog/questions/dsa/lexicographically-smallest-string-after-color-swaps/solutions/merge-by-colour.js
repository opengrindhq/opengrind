function smallestAfterColorSwaps(s, colors) {
    const black = [], white = [];
    for (const c of s) {
        if (colors[c.charCodeAt(0) - 97] === 'B') black.push(c);
        else white.push(c);
    }
    const out = [];
    let i = 0, j = 0;
    while (i < black.length || j < white.length) {
        let letter;
        if (j === white.length || (i < black.length && black[i] < white[j])) {
            letter = black[i];
            i++;
        } else {
            letter = white[j];
            j++;
        }
        out.push(letter);
    }
    return out.join('');
}
