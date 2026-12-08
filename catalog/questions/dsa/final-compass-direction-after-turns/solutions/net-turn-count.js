function finalDirection(moves) {
    const names = 'NESW';
    let d = 0;
    for (const c of moves) {
        d += c === 'R' ? 1 : -1;
    }
    return names[((d % 4) + 4) % 4];
}
