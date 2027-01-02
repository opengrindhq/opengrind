function shortestRoute(moves) {
    let x = 0, y = 0;
    for (const m of moves) {
        if (m === 'E') x++;
        else if (m === 'W') x--;
        else if (m === 'N') y++;
        else y--;
    }
    let out = '';
    for (const [letter, steps] of [['E', x], ['N', y], ['S', -y], ['W', -x]]) {
        const need = Math.max(steps, 0);
        out += letter.repeat(need);
    }
    return out;
}
