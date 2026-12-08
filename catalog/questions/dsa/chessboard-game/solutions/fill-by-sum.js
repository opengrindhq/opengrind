function winners(xs, ys) {
    const win = Array.from({length: 16}, () => new Array(16).fill(false));
    const dx = [-2, -2, 1, -1], dy = [1, -1, -2, -2];
    for (let total = 2; total <= 30; total++) {
        for (let x = 1; x <= 15; x++) {
            const y = total - x;
            if (y < 1 || y > 15) continue;
            let w = false;
            for (let k = 0; k < 4; k++) {
                const nx = x + dx[k], ny = y + dy[k];
                if (nx >= 1 && nx <= 15 && ny >= 1 && ny <= 15 && !win[nx][ny]) w = true;
            }
            win[x][y] = w;
        }
    }
    return xs.map((x, i) => (win[x][ys[i]] ? "First" : "Second"));
}
