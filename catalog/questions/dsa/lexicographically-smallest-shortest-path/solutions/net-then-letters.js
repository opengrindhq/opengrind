function shortestRoute(moves) {
    let x = 0, y = 0;
    for (const m of moves) {
        if (m === 'E') x++;
        else if (m === 'W') x--;
        else if (m === 'N') y++;
        else y--;
    }
    return 'E'.repeat(Math.max(x, 0)) + 'N'.repeat(Math.max(y, 0)) + 'S'.repeat(Math.max(-y, 0)) + 'W'.repeat(Math.max(-x, 0));
}
