function drawDiamonds(cases) {
    const out = [];
    for (const [r, c, s] of cases) {
        for (let row = 0; row < r; row++) {
            for (let i = 0; i < 2 * s; i++) {
                let line = '';
                for (let cell = 0; cell < c; cell++)
                    for (let j = 0; j < 2 * s; j++)
                        line += cellChar(i, j, s);
                out.push(line);
            }
        }
    }
    return out;
}

function cellChar(i, j, s) {
    const dy = i < s ? s - 1 - i : i - s;
    const dx = j < s ? s - 1 - j : j - s;
    const d = dy + dx;
    if (d < s - 1) return 'o';
    if (d > s - 1) return 'e';
    if (i < s) return j < s ? '/' : '\\';
    return j < s ? '\\' : '/';
}
