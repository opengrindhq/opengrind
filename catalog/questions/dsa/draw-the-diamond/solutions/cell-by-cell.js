function drawDiamonds(cases) {
    const out = [];
    for (const [r, c, s] of cases) {
        const edge = s - 1;
        for (let row = 0; row < r; row++) {
            for (let i = 0; i < 2 * s; i++) {
                const dy = i < s ? s - 1 - i : i - s;
                let line = '';
                for (let cell = 0; cell < c; cell++) {
                    for (let j = 0; j < 2 * s; j++) {
                        const dx = j < s ? s - 1 - j : j - s;
                        const d = dy + dx;
                        if (d < edge) line += 'o';
                        else if (d > edge) line += 'e';
                        else if ((i < s) === (j < s)) line += '/';
                        else line += '\\';
                    }
                }
                out.push(line);
            }
        }
    }
    return out;
}
